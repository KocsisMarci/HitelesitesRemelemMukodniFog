using Microsoft.EntityFrameworkCore;

namespace HitelesitesIdentity
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<HitelesitesRemelemMukodniFog.Models.HitelesitContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("HitelesitConnection") // vagy ahogy az appsettings.json-ban hívják
    ));


            builder.Services.AddIdentityServer(options =>
            {
                options.IssuerUri = "http://localhost:5000"; // <--- Ez lesz az "iss" (Issuer) a tokenben
            })
       .AddInMemoryApiScopes(Config.ApiScopes)
       .AddInMemoryApiResources(Config.ApiResources)   // <--- Ez adja az "aud" (Audience) mezőt
       .AddInMemoryClients(Config.Clients)
       .AddResourceOwnerValidator<HitelesitesPasswordValidator>()
       .AddProfileService<HitelesitesProfileService>()
       .AddDeveloperSigningCredential();

            builder.Services.AddControllers();


            var app = builder.Build();

           
            app.MapGet("/", () => "Hello World!");
            app.UseIdentityServer();
            app.Run();
        }
    }
}
