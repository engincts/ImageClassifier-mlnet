namespace ImageClassifier.Web.Abstractions;

/// <summary>Modelin tanıdığı sınıf adlarını (skor sırasıyla) sağlar.</summary>
public interface IClassNameProvider
{
    IReadOnlyList<string> ClassNames { get; }
}
