using secondapi.Domain.Entities;
using secondapi.Domain.Enums;

namespace secondapi.Domain.Entities;


public class PhoneNumber : BaseEntity
{
    public string Value { get; set; }
    public NumberType Type { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }

}