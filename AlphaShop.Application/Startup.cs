using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using AlphaShop.Application.Services.Interfaces;
using AlphaShop.Application.Services.Implementations;



namespace AlphaShop.Application
{
    public static class Startup
     {
        //بین اد و سرویسس باید نام اسمبلی را وارد کنیم 
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            return services;
        }
    }
}
