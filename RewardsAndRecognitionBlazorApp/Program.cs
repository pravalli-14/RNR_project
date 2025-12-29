using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Http;
//using RewardsAndRecognitionRepository.Data;
//using RewardsAndRecognitionRepository.Models;

namespace RewardsAndRecognitionBlazorApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            //builder.Services.AddHttpClient<HttpClient>(client =>
            //{
            //    client.BaseAddress = new Uri("http://localhost:5104"); // URL of RewardsAndRecognitionWebAPI
            //});

            // Register HttpClient that points to your WebAPI
            builder.Services.AddHttpClient("RNRWebAPI", client =>
            {
                client.BaseAddress = new Uri(@"http://localhost:5104/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            // When injecting HttpClient directly, use the named one above
            builder.Services.AddScoped(sp =>
                sp.GetRequiredService<IHttpClientFactory>().CreateClient("RNRWebAPI"));

            await builder.Build().RunAsync();
            //var app = builder.Build();

           
        }
    }
}
