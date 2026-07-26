using AlphaShop.Application.Common.Interfaces;
using AlphaShop.Infrastructure.Date;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlphaShop.Infrastructure.Contract
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Save()
        {
            //چون ممکن است که ما در چند قسمت از اد استفاده کنیم و اگر سیوجنجز کنار ان باشد هر بار سیو میکند و باعث سنگینی برنامه می شود پش به همن دلیل ان را در یک کلاس دیگر می نویسیم  

            _db.SaveChanges();
        }
    }
}
