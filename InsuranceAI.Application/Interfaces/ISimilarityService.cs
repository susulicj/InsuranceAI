namespace InsuranceAI.Application.Interfaces;

public interface ISimilarityService
{
    double CalculateCosineSimilarity(
        float[] vectorA,
        float[] vectorB);
}