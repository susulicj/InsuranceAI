namespace InsuranceAI.Domain.Entities;

public class DocumentPage
{
    public Guid Id { get; set; }

    public int PageNumber { get; set; }

    public string Text { get; set; } = string.Empty;

    public Guid InsurancePolicyId { get; set; }

    public InsurancePolicy InsurancePolicy { get; set; } = null!;
}