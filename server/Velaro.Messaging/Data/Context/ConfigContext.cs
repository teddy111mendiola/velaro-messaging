using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Velaro.Messaging.Data.v10Config;

namespace Velaro.Messaging.Data.Context
{
    public class ConfigContext(DbContextOptions<ConfigContext> options) : DbContext(options)
    {
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Site> Sites { get; set; }
        public DbSet<UserSite> UserSites { get; set; }
        public DbSet<Group> Group { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<V10Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("AspNetUsers");

                entity
                    .HasMany(x => x.UserSites)
                    .WithOne(x => x.User)
                    .HasPrincipalKey(x => x.UserId)
                    .HasForeignKey(x => x.UserId);

                entity
                    .HasMany(x => x.UserGroups)
                    .WithOne(x => x.User)
                    .HasPrincipalKey(x => x.UserId)
                    .HasForeignKey(x => x.UserID);
            });

            modelBuilder.Entity<Site>(entity =>
            {
                RelationalEntityTypeBuilderExtensions.ToTable((EntityTypeBuilder)entity, "Site");
            });

            modelBuilder.Entity<Company>(entity => { entity.HasKey(x => x.Id).HasName("Id"); }
            );

            modelBuilder.Entity<UserSite>(entity =>
            {
                entity.ToTable("UserSite");

                entity
                    .HasOne(x => x.Site)
                    .WithMany(x => x.UserSites)
                    .HasPrincipalKey(x => x.SiteId)
                    .HasForeignKey(x => x.SiteId);

                entity
                    .HasOne(x => x.User)
                    .WithMany(x => x.UserSites)
                    .HasPrincipalKey(x => x.UserId)
                    .HasForeignKey(x => x.UserId);
            });
        }
    }
}