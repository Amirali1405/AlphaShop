using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace AlphaShop.Domain.Entities
{
    public class Category
    {
        //تمامی دیتا انوتیشن ها ی این کلاس در کلاس کتگوری کانفیگوریشن نوشته شده(categoryconfiguration) 
        public int Id { get; set; }
        public string Name { get; set; }
        public int DisplayOrder { get; set; }
        //چون کلاس اول زیر مجموعه ی کلاس دیگری نیست باید پرنت ایدی را به شکل زیر روی حالت نال بکذاریم 
        public int? ParentId { get; set; }
        public Category ParentCategory { get; set; }
        public IEnumerable<Category> categories { get; set; }
    }
}
