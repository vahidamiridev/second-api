using secondapi.Domain.Entities;

namespace secondapi.Domain.Entities;


public class Address : BaseEntity
{
    public string Detail { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }

}