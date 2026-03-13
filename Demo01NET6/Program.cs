
using Demo01NET6.Controllers;
using Demo01NET6.Data;
using Microsoft.EntityFrameworkCore;

namespace Demo01NET6
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            builder.Services.AddControllers();

            builder.Services.AddDbContext<AppDbContext>(
                o=> o.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
                );

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "This is API doc"
                }); 
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            
            app.MapControllers();
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapGet("/XeHoi", async (AppDbContext db) =>
            {
                return db.xehois.ToList();
            } );

            app.MapPost("/XeHoi", async (XeHoi xe, AppDbContext db) => { 

                if(db.xehois.FirstOrDefault(i=>i.MaXe == xe.MaXe) == null)
                {
                    db.xehois.Add(xe);
                    db.SaveChanges();
                    return Results.Ok(xe);
                }
                return Results.BadRequest();
            } );


            app.Run();
        }
    }
}
