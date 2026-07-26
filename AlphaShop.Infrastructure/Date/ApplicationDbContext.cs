using AlphaShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AlphaShop.Infrastructure.Date
{
    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
             
        }
        public DbSet<Category> categories { get; set; }
        //برای اینمکه به دات نت بگوییم که از کتگوری کانفیگوریشن به جای دیتا دانوتیشن ها استفاه کند 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Category>().HasData
            (
                new Category() {Id = 1, Name = "موبایل", DisplayOrder = 1},
                new Category() {Id = 2, Name = "لپ تاپ", DisplayOrder = 2},
                new Category() {Id = 3, Name = "ای پد", DisplayOrder = 3}
            );
        }
    }
}
