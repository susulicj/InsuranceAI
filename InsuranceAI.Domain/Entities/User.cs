using Microsoft.AspNetCore.Identity;

namespace InsuranceAI.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<InsurancePolicy> InsurancePolicies { get; set; }
        = new List<InsurancePolicy>();

    public ICollection<Conversation> Conversations { get; set; }
        = new List<Conversation>();
}