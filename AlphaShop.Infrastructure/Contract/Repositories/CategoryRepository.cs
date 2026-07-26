using AlphaShop.Application.Common.Interfaces;
using AlphaShop.Domain.Entities;
using AlphaShop.Infrastructure.Date;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlphaShop.Infrastructure.Contract.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        //به جای اینکه مستقیما کلاس دی بی کانتکس را به کنترولر طزریق کنیم از کلاسی واسطه ای به نام کتگوری ریپازیتوی استفاده میکنیم 
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public void CreateCategory(Category category)
        {
            //چون ممکن است که ما در چند قسمت از اد استفاده کنیم و اگر سیوجنجز کنار ان باشد هر بار سیو میکند و باعث سنگینی برنامه می شود پش به همن دلیل ان را در یک کلاس دیگر می نویسیم  
            _db.categories.Add(category);
        }
    }
}
