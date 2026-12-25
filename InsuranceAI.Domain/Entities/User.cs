using Microsoft.AspNetCore.Identity;

namespace InsuranceAI.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public ICollection<InsurancePolicy> InsurancePolicies { get; set; }
        = new List<InsurancePolicy>();

    public ICollection<Conversation> Conversations { get; set; }
        = new List<Conversation>();
}