using AlphaShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlphaShop.Application.Common.Interfaces
{
    public interface ICategoryRepository
    {
        void CreateCategory(Category category);
    }
}
