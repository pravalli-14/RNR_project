
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using RewardsAndRecognitionRepository.Data;
using RewardsAndRecognitionRepository.Interfaces;
using RewardsAndRecognitionRepository.Models;
using RewardsAndRecognitionRepository.Repos;

//namespace RewardsAndRecognitionWebAPI
//{
//    public class Program
//    {
//        public static async Task Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);

//            // Add services to the container.

//            builder.Services.AddControllers();
//            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen();


//            // Add DbContext
//            builder.Services.AddDbContext<ApplicationDbContext>(options =>
//                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//            // Add Identity
//            builder.Services.AddIdentity<User, IdentityRole>()
//                .AddEntityFrameworkStores<ApplicationDbContext>()
//                .AddDefaultTokenProviders();

//            builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
//                .AddCookie(IdentityConstants.ApplicationScheme);

//            builder.Services.AddAuthorization();

//            var app = builder.Build();

//            using (var scope = app.Services.CreateScope())
//                {
//                   var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
//                  var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
//                  await DbInitializer.SeedRolesAndUsersAsync(roleManager, userManager);
//                  await DbInitializer.SeedAdminAsync(userManager, roleManager);
//               }

//                // Configure the HTTP request pipeline.
//                if (app.Environment.IsDevelopment())
//            {
//                app.UseSwagger();
//                app.UseSwaggerUI();
//            }

//            app.UseAuthorization();


//            app.MapControllers();

//            app.Run();
//        }
//    }
//}


namespace RewardsAndRecognitionWebAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers & Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // DbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Identity
            builder.Services
                .AddIdentity<User, IdentityRole>(options =>
                {
                    // Optional: configure password/lockout here
                    options.Password.RequireDigit = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequiredLength = 6;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            // Authentication (cookie)
            //builder.Services
            //    .AddAuthentication(IdentityConstants.ApplicationScheme)
            //    .AddCookie(IdentityConstants.ApplicationScheme, options =>
            //    {
            //        // These paths are mostly for MVC redirect flows;
            //        // for pure API + Blazor you usually just return 401 from API.
            //        options.LoginPath = "/api/account/login";
            //        options.LogoutPath = "/api/account/logout";
            //        options.SlidingExpiration = true;
            //    });

            builder.Services.AddAuthorization();

            builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
            // CORS – allow your Blazor app to call this API
            // Adjust origins to match your Blazor URL
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("BlazorClient", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            builder.Services.AddScoped<IUserRepo, UserRepo>();
            builder.Services.AddScoped<ITeamRepo, TeamRepo>();
            builder.Services.AddScoped<IYearQuarterRepo, YearQuarterRepo>();
            builder.Services.AddScoped<ICategoryRepo, CategoryRepo>();
            builder.Services.AddScoped<INominationRepo, NominationRepo>();
            builder.Services.AddScoped<IApprovalRepo, ApprovalRepo>();


            var app = builder.Build();

            // Seed roles & users
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

                await DbInitializer.SeedRolesAndUsersAsync(roleManager, userManager);
                await DbInitializer.SeedAdminAsync(userManager, roleManager);
            }

            // Middleware pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            //  CORS before auth
            app.UseCors("BlazorClient");

            app.UseRouting();

            //  MUST be before UseAuthorization()
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

