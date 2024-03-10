using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Core;
using ReconDevTrack.Core.Repositories;
using ReconDevTrack.Data;
using ReconDevTrack.Extensions;
using ReconDevTrack.Hubs;
using ReconDevTrack.Repositories;
using ReconDevTrack.Services;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.AspNetCore.Builder;
using ReconDevTrack.Controllers;
using Hangfire;
using Hangfire.SqlServer;
using Hangfire.Dashboard;
using ReconDevTrack.Helpers;
using NeutrinoApi;
using ReconDevTrack.Extentions;
using Serilog;

namespace ReconDevTrack
{

    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            ConfigureLogging();
        }

        public void ConfigureServices(IServiceCollection services)
        {
            var connectionString = Configuration.GetConnectionString("ReconDevTrackDbContextConnection") ?? throw new InvalidOperationException("Connection string 'ReconDevTrackDbContextConnection' not found.");       

            services.AddAuthentication();
            services.AddDbContext<ReconDevTrackDbContext>(options => options.UseSqlServer(EncryptionHelper.Decrypt(connectionString)));
            services.AddScoped<DataProtectorTokenProvider<ReconDevTrackUser>, CustomEmailConfirmationTokenProvider<ReconDevTrackUser>>();
            services.AddScoped<RoomService>();
            services.AddScoped<WaitingRoomService>();

            services.AddDefaultIdentity<ReconDevTrackUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true; options.SignIn.RequireConfirmedEmail = true;
                options.Tokens.ProviderMap.Add("CustomEmailConfirmation", new TokenProviderDescriptor(typeof(CustomEmailConfirmationTokenProvider<ReconDevTrackUser>)));
                options.Tokens.EmailConfirmationTokenProvider = "CustomEmailConfirmation";
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ReconDevTrackDbContext>();

            //services.AddDbContext<ReconDevTrackDbContext>(options => options.UseSqlServer(Configuration.GetConnectionString(connectionString)));

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

                c.OperationFilter<AuthorizeCheckOperationFilter>();
            });



            services.Configure<FtpSettings>(Configuration.GetSection("FishTrayPan"));
            services.Configure<NeutrinoApiClientSettings>(Configuration.GetSection("NeutrinoApi"));
            services.AddScoped<CustomEmailConfirmationTokenProvider<ReconDevTrackUser>>();
            services.Configure<EmailSenderOptions>(Configuration.GetSection("EmailSender"));
            services.AddTransient<IEmailSender, EmailSender>();
            services.ConfigureApplicationCookie(o =>
            {
                o.ExpireTimeSpan = TimeSpan.FromDays(5);
                o.SlidingExpiration = true;
            });

            //services.ConfigureJWT(Configuration);

            services.Configure<DataProtectionTokenProviderOptions>(o =>
                   o.TokenLifespan = TimeSpan.FromHours(3));

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
            services.AddHttpContextAccessor();
            services.AddDistributedMemoryCache();
            services.AddSession(options =>
            {
                // Set a short timeout for easy testing.
                options.IdleTimeout = TimeSpan.FromMinutes(60);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            services.AddControllersWithViews().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
                options.JsonSerializerOptions.Converters.Add(new IgnoreMethodBaseConverter());
                options.JsonSerializerOptions.IgnoreReadOnlyFields = true;
                options.JsonSerializerOptions.IgnoreReadOnlyProperties = true;
            });
            services.AddScoped<Extentions.ReconLogger>();

            //services.AddControllers().AddNewtonsoftJson(options =>
            //{
            //    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            //});

            services.AddHangfire(configuration => configuration.UseSqlServerStorage(EncryptionHelper.Decrypt(connectionString)));
            services.AddHangfireServer();
            services.AddSignalR(hubOptions =>
            {
                hubOptions.EnableDetailedErrors = true;
            });
            services.AddControllersWithViews();
            services.AddRazorPages();
            services.ConfigureCors();

            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                {
                    builder.WithOrigins("http://localhost:3000")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            AddAuthorizationPolicies(services);
            AddScoped(services);
        }

        public class CustomEmailConfirmationTokenProvider<TUser>
                              : DataProtectorTokenProvider<TUser> where TUser : class
        {
            public CustomEmailConfirmationTokenProvider(
                IDataProtectionProvider dataProtectionProvider,
                IOptions<EmailConfirmationTokenProviderOptions> options,
                ILogger<DataProtectorTokenProvider<TUser>> logger)
                                               : base(dataProtectionProvider, options, logger)
            {

            }
        }

        public class EmailConfirmationTokenProviderOptions : DataProtectionTokenProviderOptions
        {
            public EmailConfirmationTokenProviderOptions()
            {
                Name = "EmailDataProtectorTokenProvider";
                TokenLifespan = TimeSpan.FromHours(4);
            }
        }

        public class AuthorizeCheckOperationFilter : IOperationFilter
        {
            public void Apply(OpenApiOperation operation, OperationFilterContext context)
            {
                var authAttributes = context.MethodInfo?.DeclaringType?.GetCustomAttributes(true)
                                       .Union(context.MethodInfo?.GetCustomAttributes(true))
                                       .OfType<AuthorizeAttribute>();

                if (authAttributes != null && authAttributes.Any(a => a.Roles != null && (a.Roles.Contains("Administrator") || a.Roles.Contains("Manager"))))
                {
                    operation.Security = new List<OpenApiSecurityRequirement>
                    {
                        new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Id = "oauth2", // Must match the defined security scheme name in AddSecurityDefinition
                                    Type = ReferenceType.SecurityScheme
                                }
                            }] = new List<string>() {"Administrator", "Manager"}
                        }
                    };
                }
            }

        }


        public class IgnoreMethodBaseConverter : JsonConverter<MethodBase>
        {
            public override MethodBase Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                throw new NotImplementedException();
            }

            public override void Write(Utf8JsonWriter writer, MethodBase value, JsonSerializerOptions options)
            {
                // Do nothing
            }
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });

            app.UseAuthentication();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseCors();
            app.UseHangfireDashboard();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();
            app.UseSwagger();

            app.UseWhen(context => context.Request.Path.StartsWithSegments("/swagger") && !context.Request.Path.StartsWithSegments("/swagger/v1/swagger.json"), appBuilder =>
            {
                appBuilder.Use(async (context, next) =>
                {
                    if (!context.User.Identity.IsAuthenticated)
                    {
                        await context.ChallengeAsync();
                        return;
                    }
                    if (!context.User.IsInRole(Constants.Roles.Administrator))
                    {
                        context.Response.StatusCode = 403; // Forbidden
                        return;
                    }
                    await next.Invoke();
                });
            });

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });
            //RecurringJob.AddOrUpdate("send-project-notifications", () => EmailSender YourEmailService.SendProjectNotifications(), Cron.Daily);


            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = (IEnumerable<IDashboardAuthorizationFilter>)(new[] { new HangfireAuthorizationFilter() }),
                IgnoreAntiforgeryToken = true,
                AppPath = "/hangfire",
                DisplayStorageConnectionString = false,
                IsReadOnlyFunc = (DashboardContext context) => true,
                StatsPollingInterval = 5000,
                DashboardTitle = "Recon Hangfire Dashboard",
            });


            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
                endpoints.MapHub<ChatHub>("/chatHub");
                endpoints.MapProjectEntryFormEndpoints();
                //endpoints.Map("/", () => "Hello ForwardedHeadersOptions!");
            });
        }

        private void AddAuthorizationPolicies(IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy("EmployeeOnly", policy => policy.RequireClaim("EmployeeNumber"));
            });

            services.AddAuthorization(options =>
            {
                options.AddPolicy(Constants.Policies.RequireAdmin, policy => policy.RequireRole(Constants.Roles.Administrator));
                options.AddPolicy(Constants.Policies.RequireManager, policy => policy.RequireRole(Constants.Roles.Manager));
            });
        }

        private void AddScoped(IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }

        private static void ConfigureLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .WriteTo.File(
                    Path.Combine("Logs", "ReconOutput.log"),
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level}] {Message}{NewLine}{Exception}")
                .CreateLogger();
        }
    }

}
