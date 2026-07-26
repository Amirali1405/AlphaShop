using System;
using System.Collections.Generic;
using System.Text;

namespace AlphaShop.Application.Common.Interfaces
{
    public interface IUnitOfWork
    {
        //گاهی اوقات در این قسمت به جای وید از اینت هم استفاده میکنند که مشکلی ندارد و هر دو درست 
        void Save();
    }
}
