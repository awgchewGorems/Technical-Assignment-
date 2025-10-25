using Api.models;
using Api.Models;
using Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<UserRole> UserRole { get; set; }
        public DbSet<Items> Items { get; set; }

           public DbSet<UserWithRoleDto> UserWithRoleDtos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>()
                .ToTable("Users")
                .HasKey(u => u.UserId);

            modelBuilder.Entity<Roles>()
                .ToTable("Roles")
                .HasKey(r => r.Roleid);

            modelBuilder.Entity<UserRole>()
                .ToTable("UserRole")
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<Items>()
                .ToTable("Items")
                .HasKey(i => i.Id); 
            modelBuilder.Entity<UserWithRoleDto>().HasNoKey();


        }
    }
}