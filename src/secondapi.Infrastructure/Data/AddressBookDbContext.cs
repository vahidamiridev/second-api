using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using secondapi.Domain.Entities;
using secondapi.Infrastructure.Data.Configurations;

namespace secondapi.Infrastructure.Data;


public class AddressBookDbContext : DbContext
{
    private readonly IConfiguration _configuration;
    public AddressBookDbContext(IConfiguration configuration)
    {
        this._configuration = configuration;
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        var connectionString = _configuration.GetConnectionString("AddressBookDatabase");
        optionsBuilder.UseSqlServer(connectionString);
    }
    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AddressConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PhoneNumberConfiguration).Assembly);


    }
    public DbSet<User> Users { get; set; }
    public DbSet<PhoneNumber> PhoneNumbers { get; set; }
    public DbSet<Address> Addresses { get; set; }
}