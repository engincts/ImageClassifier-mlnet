# Teknik Mimari ve Çalışma Prensibi

Bu doküman projenin **nasıl çalıştığını** uçtan uca anlatır: hangi algoritma, hangi model,
veri nasıl akıyor, kod neden bu şekilde bölündü ve sonuçları nasıl yorumlamalıyız.
Amaç, kafanda hiçbir soru işareti kalmaması.

---

## 1. Proje ne yapıyor?

Bir fatura görseli alıyoruz ve onun **hangi sağlayıcıya/markaya** ait olduğunu tahmin
ediyoruz (DKV, BP, Shell, AS24, Edenred...). Her sağlayıcının faturası kendine özgü bir
şablon kullanır — farklı logo, farklı yerleşim, farklı renk düzeni. Bu görsel farklar,
problemi bir **görüntü sınıflandırma (image classification)** problemine dönüştürür.

Proje iki ayrı uygulamadan oluşur:

1. **ImageClassifier.Train** — Konsol uygulaması. Etiketli görsellerle bir model eğitir ve
   sonucu `model.zip` olarak diske yazar. (Eğitim bir kere yapılır.)
2. **ImageClassifier.Web** — Web uygulaması. `model.zip`'i yükler ve bir arayüz + API
   üzerinden canlı tahmin yapar. (Sürekli çalışır.)

İkisi `model.zip` dosyası üzerinden haberleşir: Train üretir, Web tüketir.

---

## 2. Algoritma: Transfer Learning (ResNet v2 101)

### Neden sıfırdan model eğitmiyoruz?

Bir görüntü modelini sıfırdan eğitmek milyonlarca görsel ve çok güçlü donanım ister.
Bizim elimizde sınıf başına ~30-100 görsel var. Bu yüzden **transfer learning** kullanıyoruz.

### Transfer learning nedir?

Daha önce milyonlarca görselle eğitilmiş, görüntülerden genel özellikler (kenar, şekil,
doku, desen) çıkarmayı öğrenmiş bir model alıyoruz: **ResNet v2 101**. Bu modelin
"görmeyi öğrenmiş" kısmını olduğu gibi koruyup, sadece en sondaki **karar katmanını**
kendi sınıflarımız (dkv, bp, shell...) için yeniden eğitiyoruz.

Benzetme: ResNet, görsel okur-yazarlığı olan bir uzman gibi. Biz ona sıfırdan görmeyi
öğretmiyoruz; sadece "bu işaretlere bakınca DKV de, şunlara bakınca Shell de" diye
kısa bir kurs veriyoruz.

### Bottleneck (darboğaz) hesaplaması — logların açıklaması

Eğitim çalışırken loglarda önce şunu görürsün:

```
Phase: Bottleneck Computation, Dataset used: Validation, Image Index: 1..80
Phase: Bottleneck Computation, Dataset used: Train, Image Index: 1..295
```

Bu, **en uzun süren aşama** ve şu demek: her görsel, ResNet'in içinden bir kez geçiriliyor
ve modelin son katmandan önceki çıktısı (görselin "özet temsili" = bottleneck/feature
vektörü) hesaplanıp saklanıyor. Bu işlem her görsel için yalnızca **bir kez** yapılır ve
sonuç önbelleğe alınır.

Sonra şunu görürsün:

```
Phase: Training, Epoch: 0..20, Accuracy: ...
```

Bu aşama **çok hızlıdır**, çünkü artık ağır ResNet'i tekrar çalıştırmıyoruz; sadece
önceden hesaplanmış özet vektörler üzerinde küçük karar katmanını 20 epoch (tur) boyunca
eğitiyoruz. Bu yüzden featurization dakikalar sürerken, epoch'lar saniyeler içinde akar.

---

## 3. Veri akışı (eğitim tarafı)

```
assets/images/<marka>/*.png
        │
        ▼
1) Görselleri yükle  (klasör adı = etiket)
        │
        ▼
2) Karıştır (shuffle) + %80 eğitim / %20 test olarak böl
        │
        ▼
3) Ön işleme:
   - Etiketi sayıya çevir   (MapValueToKey:  "dkv" -> 0, "bp" -> 1 ...)
   - Görsel byte'larını oku (LoadRawImageBytes)
        │
        ▼
4) Transfer learning eğitimi (ResNet bottleneck + karar katmanı)
        │
        ▼
5) Test setiyle değerlendir (accuracy / log-loss)
        │
        ▼
6) model.zip olarak kaydet
```

Önemli nokta: Ön işleme adımları (etiket dönüşümü + görsel okuma) **eğitim pipeline'ının
içine** gömülür. Bu sayede kaydedilen `model.zip`, girdi olarak doğrudan ham görsel yolu
(`ImagePath`) kabul eder — yani web tarafında ekstra bir hazırlık yapmadan görsel verip
tahmin alabiliriz.

---

## 4. SOLID mimarisi: kod neden bu şekilde bölündü?

Tüm iş tek bir `Main` fonksiyonunda yazılabilirdi. Ama her adımı ayrı bir sınıfa ve
arayüze bölmek kodu okunur, test edilebilir ve değiştirilebilir kılar. Her sınıfın **tek
bir sorumluluğu** var:

| Katman | Sınıf | Sorumluluk |
|--------|-------|------------|
| Abstractions | `IImageDataLoader` | Görselleri bir kaynaktan yükleme sözleşmesi |
| Abstractions | `IDatasetFactory` | Veriyi eğitim/test bölme sözleşmesi |
| Abstractions | `IModelTrainer` | Model eğitme sözleşmesi |
| Abstractions | `IModelEvaluator` | Değerlendirme sözleşmesi |
| Abstractions | `IModelStorage` | Kaydetme/yükleme sözleşmesi |
| Abstractions | `IImagePredictor` | Tek görsel tahmin sözleşmesi |
| Data | `FolderImageDataLoader` | Klasör yapısından görselleri okur |
| Data | `MlDatasetFactory` | IDataView'e çevirir, karıştırır, böler |
| Training | `ImageClassificationModelTrainer` | ResNet transfer learning pipeline'ı kurar ve eğitir |
| Training | `MulticlassModelEvaluator` | Accuracy/log-loss hesaplar |
| Persistence | `ZipModelStorage` | model.zip yazar |
| Prediction | `ImagePredictor` | Tek görsel için tahmin üretir |
| Workflow | `TrainingWorkflow` | Adımları sırayla yürütür |
| (kök) | `Program.cs` | Somut sınıfları birleştirir (composition root) |

### SOLID prensipleri kodda nerede?

- **S — Single Responsibility:** Her sınıf tek iş yapar (yükle / böl / eğit / değerlendir /
  kaydet / tahmin). Bir şeyi değiştirmek için tek bir yere bakarsın.
- **O — Open/Closed:** Yeni bir veri kaynağı (ör. veritabanından görsel) ya da farklı bir
  model mimarisi eklemek istersen, ilgili arayüzü uygulayan **yeni bir sınıf** yazarsın;
  mevcut kodu değiştirmezsin. (Görsel modeli OCR+metin modeliyle değiştirmek de bu sayede
  kolay.)
- **L — Liskov Substitution:** Her implementasyon, ait olduğu arayüzün yerine sorunsuz
  geçebilir.
- **I — Interface Segregation:** Arayüzler küçük ve tek metotlu; kimse kullanmadığı
  metotlara bağımlı değil.
- **D — Dependency Inversion:** `TrainingWorkflow` somut sınıflara değil, **arayüzlere**
  bağlı. Hangi somut sınıfın kullanılacağına `Program.cs` karar verir. Bağımlılıklar
  yukarıdan enjekte edilir.

---

## 5. Model dosyası (model.zip) içinde ne var?

`model.zip` aslında bir ZIP arşivi ve içinde şunlar bulunur:

- Ön işleme adımları (etiket↔sayı eşlemesi, görsel okuma transformu)
- Yeniden eğitilmiş ResNet grafiği (dondurulmuş ağırlıklar + bizim eğittiğimiz karar katmanı)
- Sınıf etiketleri (model "0" yerine "dkv" yazabilsin diye)

Bu yüzden tek dosya yeterli: hem nasıl ön işlenir, hem nasıl tahmin yapılır, hem de sayıyı
etikete nasıl çevirir — hepsi içinde.

---

## 6. Tahmin akışı (web tarafı)

```
Tarayıcı: kullanıcı görseli sürükler
        │  (POST /predict, form-data)
        ▼
ASP.NET Core minimal API
        │
        ├─ Görseli geçici dosyaya yazar
        ├─ PredictionEnginePool ile model.zip'ten tahmin alır
        ├─ En yüksek skoru güven (confidence) olarak hesaplar
        └─ JSON döner:  { label: "dkv", confidence: 92.5 }
        │
        ▼
Arayüz: marka adını ve güven çubuğunu gösterir
```

`PredictionEnginePool` kullanmamızın sebebi: web sunucusu aynı anda birçok isteği işler;
bu havuz, tahmin motorunu **thread-safe** ve verimli şekilde paylaştırır. (Tek bir
PredictionEngine'i paylaşmak güvenli olmazdı.)

---

## 7. Sonuçları yorumlama (metrikler)

Eğitim sonunda üç sayı yazılıyor:

- **Micro accuracy (%92.5):** Genel doğruluk = doğru tahmin / toplam tahmin. Çok örnekli
  sınıflar sonucu daha çok etkiler.
- **Macro accuracy (%87.4):** Her sınıfın doğruluğunun ortalaması. Küçük sınıfı büyük sınıfla
  **eşit** ağırlıkta sayar. Micro'dan düşükse, küçük sınıflar (ör. edenred) büyük sınıflar
  kadar iyi tanınmıyor demektir → veri dengesizliğinin işareti.
- **Log-loss (0.25):** Modelin ne kadar "emin ve doğru" olduğunu ölçer. Düşük olması iyidir;
  emin olup yanlış bilmeyi cezalandırır.

### Dikkat: yanıltıcı "Validation Accuracy: 0.0125"

Eğitim sırasında her epoch'ta `Validation Accuracy: 0.0125` gibi çok düşük değerler görürsün.
**Buna bakma.** Bu, ML.NET'in `ImageClassificationTrainer`'ının kendi iç validation metriği
ve etiket sırası eşleşmesi yüzünden ham/yanlış raporlanıyor. Asıl güvenilecek değer, eğitim
bittikten sonra bizim `MulticlassModelEvaluator`'ımızın test setinde hesapladığı **%92.5**.

### Train accuracy neden %98'e çıkıyor?

Küçük veri setinde model eğitim verisini kolayca "ezberler", o yüzden train accuracy yüksek
çıkar. Önemli olan **test** accuracy'sinin de yüksek olması (%92.5) — bu, modelin sadece
ezberlemediğini, gerçekten genelleyebildiğini gösterir.

---

## 8. Veri dengesi ve doğruluk

Sınıf sayıları eşit değilse (ör. dkv 103, edenred 33) model çoğunluğa kayabilir. Pratik
kural: **2-3 kattan fazla dengesizlikten kaçın.** Dengelemenin doğru yolu, fazla görselleri
teste eklemek değil — bu accuracy'yi yapay olarak şişirir. Doğru yol, büyük sınıfları
makul bir tavana (ör. 60) kırpıp fazlalıkları **hem eğitim hem test dışında** bırakmaktır.
Test seti de dengeli olduğunda Micro ile Macro birbirine yaklaşır (bu iyi işarettir).

---

## 9. Konfigürasyon (TrainingOptions)

Tüm ayarlar tek yerde, `Configuration/TrainingOptions.cs`:

| Ayar | Varsayılan | Anlamı |
|------|-----------|--------|
| `ImagesFolder` | `assets/images` | Veri klasörü (otomatik bulunur) |
| `ModelPath` | `model.zip` | Çıktı model dosyası |
| `Epoch` | 50 | Karar katmanının kaç tur eğitileceği |
| `BatchSize` | 10 | Her adımda işlenen görsel sayısı |
| `LearningRate` | 0.01 | Öğrenme hızı |
| `TestFraction` | 0.2 | Test payı (%20) |

---

## 10. Sınırlar ve geliştirme yönleri

- **Kapalı küme (closed-set):** Model her görseli mutlaka eğitilen markalardan birine atar;
  "bunların hiçbiri değil" diyemez. Alakasız bir görsel bile bir markaya etiketlenir.
  Çözüm: güven eşiği, "other/diğer" sınıfı, ya da top-3 tahmin.
- **Görsel benzerlik:** Şablonları birbirine çok benzeyen markalar piksellerden ayırt
  edilemeyebilir. Bu durumda **OCR + metin sınıflandırma** (markayı yazıdan okumak) daha
  isabetli olur — mevcut SOLID yapıda `IImagePredictor`'ı değiştirerek eklenebilir.
- **Confusion matrix:** Tek bir accuracy yerine, hangi markanın hangisiyle karıştırıldığını
  gösteren bir matris çok daha açıklayıcıdır ve eklenebilir.
- **Deployment:** Şu an lokal çalışıyor; Docker'a alıp bir sunucuya/buluta deploy ederek
  kalıcı bir endpoint hâline getirilebilir.