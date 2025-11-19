using System.Collections.Generic;
namespace investify.Models;

public class User : BaseModel
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    public string VerificationStatus { get; set; }
    public ICollection<Idea> Ideas { get; set; }
    public ICollection<Proposal> Proposals { get; set; }
    public ICollection<Transaction> Transactions { get; set; }
    public ICollection<Subscription> Subscriptions { get; set; }
}