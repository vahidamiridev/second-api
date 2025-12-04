using secondapi.Domain.Entities;

namespace secondapi.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public List<Address> Addresses { get; set; }
    public List<PhoneNumber> PhoneNumbers { get; set; } 
}