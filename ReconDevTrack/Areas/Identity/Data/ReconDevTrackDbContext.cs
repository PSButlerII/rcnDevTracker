using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Models;
using System.Reflection.Emit;

namespace ReconDevTrack.Data;

public class ReconDevTrackDbContext : IdentityDbContext<ReconDevTrackUser>
{

    public ReconDevTrackDbContext(DbContextOptions<ReconDevTrackDbContext> options)
        : base(options)
    {
    }

    public DbSet<ProjectEntryForm> ProjectLists { get; set; }
    public DbSet<ProjectFile> ProjectFiles { get; set; }
    public DbSet<ShopService> ShopServices { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Models.Location> Locations { get; set; }
    public DbSet<UserConnection> chatrooms { get; set; }
    public DbSet<TableView> TableViews { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<RoomState> RoomStates { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<ProjectEntryForm>()
        .HasMany(p => p.ProjectFiles)
        .WithOne(f => f.ProjEntForm)
        .HasForeignKey(f => f.ProjectId);

        builder.Entity<ShopService>()
       .Property(s => s.Price)
       .HasColumnType("decimal(18, 2)"); // Specify the appropriate precision and scale

        builder.Entity<UserConnection>()
        .HasOne(uc => uc.RoomState)
        .WithMany(rs => rs.Occupants)
        .HasForeignKey(uc => uc.RoomStateId);

        base.OnModelCreating(builder);

        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        builder.ApplyConfiguration(new IdentityUserConfiguration());

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLazyLoadingProxies(); // Enable lazy loading
        base.OnConfiguring(optionsBuilder);
    }

}

public class IdentityUserConfiguration : IEntityTypeConfiguration<ReconDevTrackUser>
{
    public void Configure(EntityTypeBuilder<ReconDevTrackUser> builder)
    {
        builder.ToTable("AspNetUsers");
        builder.Property(p => p.FirstName).HasColumnName("FirstName");
        builder.Property(p => p.LastName).HasColumnName("LastName");
        builder.Property(p => p.City).HasColumnName("City");
        builder.Property(p => p.State).HasColumnName("State");
        builder.Property(p => p.Zip).HasColumnName("Zip");
        builder.Property(p => p.Country).HasColumnName("Country");

    

    }
}

