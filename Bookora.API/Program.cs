using Bookora.Application.Repositories;
using Bookora.Application.Services;
using Bookora.Infrastructure.Persistence;
using Bookora.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
namespace Bookora.API

{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<BookoraDbContext>(options =>
     options.UseSqlServer(
         builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();

            builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
            builder.Services.AddScoped<IResourceService, ResourceService>();

            builder.Services.AddScoped<INewsletterRepository, NewsletterRepository>();
            builder.Services.AddScoped<INewsletterService, NewsletterService>();

            builder.Services.AddScoped<IContactRepository, ContactRepository>();
            builder.Services.AddScoped<IContactService, ContactService>();

            builder.Services.AddScoped<ILandingPageService, LandingPageService>();
            builder.Services.AddScoped<IMarqueeRepository, MarqueeRepository>();

            builder.Services.AddScoped<IMarqueeService, MarqueeService>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
