using BusinessLayer.Abstract;
using BusinessLayer.Implementation;
using DataAccessLayer;
using WebAPI.Components;

namespace WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddScoped<IKorisnikRepository, KorisnikRepository>();
            builder.Services.AddScoped<IOglasRepository, OglasRepository>();
            builder.Services.AddScoped<IPrijavaRepository, PrijavaRepository>();
            builder.Services.AddScoped<IKorisnikBusiness, KorisnikBusiness>();
            builder.Services.AddScoped<IOglasBusiness, OglasBusiness>();
            builder.Services.AddScoped<IPrijavaBusiness, PrijavaBusiness>();
            builder.Services.AddScoped<WebAPI.Services.UserSession>();
            builder.Services.AddScoped<IKategorijaRepository, KategorijaRepository>();

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
