using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ChatGptNet;
using ChatGptNet.ServiceConfigurations;
using Hangfire;
using Hangfire.Redis.StackExchange;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using StackExchange.Redis;
using Velaro.Messaging.AI;
using Velaro.Messaging.Cache;
using Velaro.Messaging.Configuration;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Customers.Miniwarehousing;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.AccelaCivic;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Integrations.Email;
using Velaro.Messaging.Integrations.Facebook;
using Velaro.Messaging.Integrations.Twilio;
using Velaro.Messaging.Integrations.Twitter;
using Velaro.Messaging.Integrations.Web;
using Velaro.Messaging.Integrations.WhatsApp;
using Velaro.Messaging.JsonConverters;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.Calls;
using Velaro.Messaging.Services.CRM.Accela;
using Velaro.Messaging.Services.CRM.NetSuite;
using Velaro.Messaging.Services.Shopify;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared;
using Velaro.Shared.Services;
using IWhatsAppApi = Velaro.Messaging.Integrations.WhatsApp.IWhatsAppApi;

namespace Velaro.Messaging
{
    public class Startup
    {
        private static readonly ILoggingService LoggingService = new LoggingService<Startup>();
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(options =>
            {
              
                options.AddPolicy(CorsPolicy.Messenger, builder =>
                {
                    builder.WithOrigins("*")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
                
                var clientOrigins = new List<string>
                {
                    AppSettings.MessagingClientUrl,
                    AppSettings.AdminClientUrl,
                    "https://admin-staging.velaro.com"
                };
                
                if (string.Equals(AppSettings.AspNetCoreEnvironment, "Development", StringComparison.OrdinalIgnoreCase))
                {
                    clientOrigins.Add("https://localhost:9002");
                    clientOrigins.Add("http://localhost:9002");
                }

                options.AddPolicy(CorsPolicy.Client, builder =>
                {
                    builder
                        .WithOrigins(clientOrigins.ToArray())
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()
                        .WithExposedHeaders("Content-Disposition");
                });
            });

            services.AddControllersWithViews().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.Converters.Add(new InvitationViewModelConverter());
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Error;
            });

            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                },
                ReferenceLoopHandling = ReferenceLoopHandling.Error // Optional: Handles circular references
            };

            var key = Encoding.ASCII.GetBytes(AppSettings.JwtSecret);

            services.AddNodeServices(options => options.InvocationTimeoutMilliseconds = 600000 * 5);
            //services.AddDataProtection().SetApplicationName("velaro-messaging");
            //.PersistKeysToFileSystem(new DirectoryInfo(@"C:\velaro\temp-keys\"));
            services.AddAuthentication(x =>
                {
                    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(x =>
                {
                    x.RequireHttpsMetadata = false;
                    x.SaveToken = true;
                    x.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = false,
                        ValidateAudience = false
                    };

                    // We have to hook the OnMessageReceived event in order to
                    // allow the JWT authentication handler to read the access
                    // token from the query string when a WebSocket or 
                    // Server-Sent Events request comes in.

                    // Sending the access token in the query string is required due to
                    // a limitation in Browser APIs. We restrict it to only calls to the
                    // SignalR hub in this code.
                    // See https://docs.microsoft.com/aspnet/core/signalr/security#access-token-logging
                    // for more information about security considerations when using
                    // the query string to transmit the access token.
                    x.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];

                            // If the request is for our hub...
                            var path = context.HttpContext.Request.Path;

                            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/ClientHub"))
                            {
                                // Read the token out of the query string
                                context.Token = accessToken;
                            }

                            return Task.CompletedTask;
                        }
                    };
                });

            services.AddDbContext<MessagingContext>(options =>
            {
                options.EnableDetailedErrors()
                    .UseLazyLoadingProxies();

                options.UseSqlServer(
                        AppSettings.ReadWriteConnectionString,
                        sqlServerOptions =>
                        {
                            sqlServerOptions.EnableRetryOnFailure();
                            sqlServerOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                        });
            });

            services.AddDbContextFactory<MessagingContext>(options =>
            {
                options.EnableDetailedErrors()
                    .UseLazyLoadingProxies();

                options.UseSqlServer(
                        AppSettings.ReadWriteConnectionString,
                        sqlServerOptions =>
                        {
                            sqlServerOptions.EnableRetryOnFailure();
                            sqlServerOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                        });
            }, ServiceLifetime.Scoped);

            services.AddDbContext<ReadOnlyMessagingContext>(options =>
            {
                options.EnableDetailedErrors();
                
                options.UseSqlServer(
                        AppSettings.ReadOnlyConnectionString,
                        sqlServerOptions =>
                        {
                            sqlServerOptions.EnableRetryOnFailure();
                            sqlServerOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                        });
            });

            services.AddDbContext<ConfigContext>(options =>
            {
                options.EnableDetailedErrors();
                
                options.UseSqlServer(
                        AppSettings.ConfigDatabaseConnectionString,
                        sqlServerOptions =>
                        {
                            sqlServerOptions.EnableRetryOnFailure();
                            sqlServerOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                        });
            });
            // todo: set httpclient policy
            services.AddHttpClient();
            services.AddTransient<HealthCheckService>();
            services.AddTransient<IRoutingService, RoutingService>();
            services.AddTransient<ISmsService, SmsService>();
            services.AddTransient<IAutomationService, WebAutomationService>()
                .AllowLazy<IAutomationService>();
            services.AddTransient<WebAutomationService>().AllowLazy<WebAutomationService>();
            services.AddTransient<WhatsAppAutomationService>().AllowLazy<WhatsAppAutomationService>();
            services.AddTransient<WhatsAppWorkflowService>().AllowLazy<WhatsAppWorkflowService>();
            services.AddTransient<IvrAutomationService>().AllowLazy<IvrAutomationService>();
            services.AddTransient<BotProfileService>();
            services.AddTransient<ConversationReportService>();
            services.AddTransient<SentimentReportService>();
            services.AddTransient<AutoAssignService>().AllowLazy<AutoAssignService>();
            services.AddTransient<IAutoResponder, AutoResponder>();
            services.AddTransient<BlobStorageService>();
            services.AddTransient<IFacebookApi, FacebookApi>();
            services.AddTransient<IFacebookClient, FacebookClient>();
            services.AddTransient<IFacebookWebhookHandler, FacebookWebhookHandler>();
            services.AddTransient<IFacebookMessageSender, FacebookMessageSender>();
            services.AddTransient<IFacebookMessageReceiver, FacebookMessageReceiver>();
            services.AddTransient<IGoogleTranslateService, GoogleTranslateService>();
            services.AddTransient<IMessageSender, MessageSender>();
            services.AddTransient<INgrokService, NgrokService>();
            services.AddTransient<RuleService>();
            services.AddTransient<ITwilioVoiceService, TwilioIvrService>();
            services.AddTransient<IPronunciationNormalizationService, PronunciationNormalizationService>();
            services.AddTransient<IIVRVoiceConfigurationsService, IVRVoiceConfigurationsService>();
            services.AddTransient<IIVRErrorHandlingService, IVRErrorHandlingService>();
            // services.AddSingleton<IConversationRelayService, ConversationRelayService>();
            services.AddTransient<IAssignmentService, AssignmentService>();
            services.AddTransient<ContactService>();
            services.AddTransient<INetSuiteApi, NetSuiteApi>();
            services.AddTransient<IWhatsAppApi, WhatsAppApi>();
            services.AddTransient<INetSuiteAuthService, NetSuiteAuthService>();
            services.AddTransient<INetSuiteRequestTokenService, NetSuiteRequestTokenService>();
            services.AddTransient<INetSuiteSearchService, NetSuiteSearchService>();
            services.AddTransient<INetSuiteWorkflowService, NetSuiteWorkflowService>();
            services.AddTransient<INetSuiteUtils, NetSuiteUtils>();
            services.AddTransient<IOAuth1Service, OAuth1Service>();
            services.AddTransient<IMessageService, MessageService>();
            services.AddTransient<IPkceService, PkceService>();
            services.AddTransient<IScheduleService, ScheduleService>();
            services.AddTransient<ISentimentAnalyzer, SentimentAnalyzer>();
            services.AddTransient<ITwitterApi, TwitterApi>();
            services.AddTransient<ITwitterClientFactory, TwitterClientFactory>();
            services.AddTransient<ITwitterMessageSender, TwitterMessageSender>();
            services.AddTransient<ITwitterMessageReceiver, TwitterMessageReceiver>();
            services.AddTransient<ITwitterRequestTokenService, TwitterRequestTokenService>();
            services.AddTransient<ITwitterWebhookHandler, TwitterWebhookHandler>();
            services.AddTransient<ITwilioApi, TwilioApi>();
            services.AddTransient<ITwilioMessageReceiver, TwilioMessageReceiver>();
            services.AddTransient<ITwilioMessageSender, TwilioMessageSender>();
            services.AddTransient<IWebMessageReceiver, WebMessageReceiver>();
            services.AddTransient<IWebMessageSender, WebMessageSender>();
            services.AddTransient<IVirusScanner, VirusScanner>();
            services.AddTransient<IEmailMessageSender, EmailMessageSender>();
            services.AddTransient<IEmailMessageReceiver, EmailMessageReceiver>();
            services.AddTransient<IWhatsAppWebhookHandler, WhatsAppWebhookHandler>();
            services.AddTransient<IWhatsAppMessageReceiver, WhatsAppMessageReceiver>();
            services.AddTransient<IWhatsAppMessageSender, WhatsAppMessageSender>();
            services.AddTransient<IEmailService, MailgunService>();
            services.AddHttpClient<MailgunService>();
            services.AddTransient<IOpenAIService, OpenAIService>();
            services.AddTransient<IFileStorageService, FileStorageService>();
            services.AddTransient<ICustomActionService, CustomActionService>();
            services.AddTransient<WorkflowJobRunner>();
            services.AddTransient<ISiteService, SiteService>().AllowLazy<ISiteService>();
            services.AddTransient<TriggerRuleRunner>();
            services.AddTransient<TeamAvailabilityService>();
            services.AddTransient<ClientHubSender>();
            services.AddTransient<MessengerHubSender>();
            //services.AddTransient<AITestHubSender>();
            services.AddTransient<IAiFunctions, AiFunctions>().AllowLazy<IAiFunctions>();
            services.AddTransient<ExpressionEvaluator>().AllowLazy<ExpressionEvaluator>();
            services.AddTransient<DeploymentService>();
            services.AddSingleton<SubscriptionCache>();
            services.AddScoped<HttpRequestData>();
            services.AddTransient<ITranscriptService, TranscriptService>();
            services.AddTransient<IArchiveService, ArchiveService>();
            services.AddTransient<WorkflowService>().AllowLazy<WorkflowService>();
            services.AddTransient<WorkflowJobProcessor>().AllowLazy<WorkflowJobProcessor>();
            services.AddTransient<IFormstackApi, FormstackApi>();
            services.AddTransient<WorkflowHangfireService>();
            services.AddTransient<ISiteSettingsService, SiteSettingsService>();
            services.AddTransient<TransferService>();
            services.AddTransient<InvitationService>();
            services.AddTransient<IMiniwarehousingService, MiniwarehousingService>();
            services.AddTransient<IAzureIndexService, AzureIndexService>();
            services.AddTransient<CallProvider>();
            services.AddTransient<CallService>().AllowLazy<CallService>();
            services.AddTransient<SurveyService>();
            services.AddTransient<MissedChatService>();
            services.AddTransient<SubscriptionService>();
            services.AddTransient<ConversationService>().AllowLazy<ConversationService>();
            services.AddTransient<ConversationBaseServiceFactory>();
            services.AddTransient<DataDisclosureOptOutService>();
            services.AddTransient<InvitationInteractionService>().AllowLazy<InvitationInteractionService>();
            services.AddTransient<IPythonService, PythonService>();
            services.AddTransient<AIService>();
            services.AddTransient<CsvExportService>();
            services.AddTransient<SyncService>();
            services.AddTransient<ChatWindowService>();
            services.AddTransient<ICobrowseService, CobrowseService>();
            services.AddHttpClient<IAccelaCivicApi, AccelaCivicApi>();
            services.AddTransient<IAccelaCivicWorkflowService, AccelaCivicWorkflowService>();
            services.AddTransient<IAccelaCivicSendEmailNotification, AccelaCivicSendEmailNotification>();
            services.AddTransient<IAccelaCivicSearchService, AccelaCivicSearchService>();
            services.AddTransient<IAccelaUtils, AccelaUtils>();
            services.AddTransient<TeamService>();
            services.Configure<McpConfiguration>(_configuration);
            services.AddScoped<IMcpClientFactory, McpClientFactory>();
            services.AddTransient<IShopifyMcpClient, ShopifyMcpClient>();
            services.AddTransient<IMcpWorkflowBridge, McpWorkflowBridge>();
            services.AddSingleton<IShopifyTokenStore, InMemoryShopifyTokenStore>();
            services.AddTransient<IShopifyOAuthService, ShopifyOAuthService>();
            services.AddHttpClient<IGeoLocationService, GeoLocationService>();
            services.AddSingleton<IGeoLocationService, GeoLocationService>();
            services.AddTransient<IMessageScrubberService, MessageScrubberService>();

            services.AddTransient<Func<string, ConversationBaseService>>(sp => type =>
            {
                return type switch
                {
                    ConversationBaseType.Conversation => sp.GetRequiredService<ConversationService>(),
                    ConversationBaseType.Call => sp.GetRequiredService<CallService>(),
                    _ => throw new ArgumentException("Unsupported conversation type")
                };
            });

            services.AddSingleton<AppCache>();
            services.AddSingleton<MemoryCache>();
            services.AddSingleton<RedisCache>();

            // Register StackExchange.Redis connection as a singleton
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var configuration = ConfigurationOptions.Parse(AppSettings.RedisConnection, true);
                return ConnectionMultiplexer.Connect(configuration);
            });

            services.AddHttpContextAccessor();
            services.AddChatGpt(options =>
            {
                options.UseAzure(resourceName: "openai-test-velaro", apiKey: AppSettings.OpenAiApiKey,
                    authenticationType: AzureAuthenticationType.ApiKey);
                options.DefaultModel = "gpt-4o-test";
            });
            if (AppSettings.AspNetCoreEnvironment == "Development")
            {
                services.AddSignalR(options =>
                {
                    options.EnableDetailedErrors = true;
                    options.MaximumReceiveMessageSize = 3276800; // Match Velaro Cobrowse settings
                }).AddNewtonsoftJsonProtocol();
            }
            else
            {
                services.AddSignalR(options =>
                {
                    options.EnableDetailedErrors = true;
                    options.MaximumReceiveMessageSize = 3276800; // Match Velaro Cobrowse settings
                }).AddAzureSignalR(AppSettings.AzureSignalRServiceConnectionString)
                    .AddNewtonsoftJsonProtocol();
            }

            var redisOptions = new RedisStorageOptions
            {
                Prefix = "{hangfire:messaging}"
            };


            bool.TryParse(AppSettings.HangfireEnabled, out var hangfireEnabled);
            if (hangfireEnabled)
            {
                services.AddHangfire(configuration => configuration
                    .UseRecommendedSerializerSettings()
                    .UseRedisStorage(AppSettings.RedisConnection, redisOptions));

                services.AddHangfireServer(options =>
                {
                    options.Queues = ["messaging"];
                    options.SchedulePollingInterval = TimeSpan.FromMilliseconds(500);
                });
            }

            services.AddScoped<CheckUserDisabledAttribute>();
        }

        public void Configure(IApplicationBuilder app, IServiceProvider serviceProvider)
        {
            if (AppSettings.AspNetCoreEnvironment == "Development")
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler(exceptionHandlerApp =>
                {
                    exceptionHandlerApp.Run(async context =>
                    {
                        var feature = context.Features.Get<IExceptionHandlerPathFeature>();
                        var ex      = feature?.Error;

                        // log it (attach a correlation id you’ll also return)
                        var errorId = Guid.NewGuid().ToString("n");
                        LoggingService.Exception(ex, new Dictionary<object, object?>
                        {
                            ["errorId"] = errorId,
                            ["siteId"]  = context.Request.GetSiteId(),
                            ["path"]    = feature?.Path,
                            ["method"]  = context.Request.Method
                        });

                        if (!context.Response.HasStarted)
                        {
                            context.Response.StatusCode  = StatusCodes.Status500InternalServerError;
                            context.Response.ContentType = "text/plain; charset=utf-8";
                            await context.Response.WriteAsync($"Stage error id: {errorId}\n{ex}");
                        }
                    });
                });
            }
            app.UseWebSockets();
            app.UseConversationRelay();
            app.UseRouting();
            app.UseStaticFiles();
            app.UseCors(CorsPolicy.Client);
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(options =>
            {
                options.MapControllers();
                options.MapDefaultControllerRoute();
                options.MapHub<ClientHub>("ClientHub");
                options.MapHub<MessengerHub>("MessengerHub");
                options.MapHub<CobrowseHub>("EventHub"); // Velaro Cobrowse EventHub
                //options.MapHub<AITestHub>("AITestHub");
            });

            GlobalConfiguration.Configuration.UseActivator(new HangfireActivator(serviceProvider));

            bool.TryParse(AppSettings.HangfireEnabled, out var hangfireEnabled);
            if (hangfireEnabled)
            {
                app.UseHangfireDashboard("/hangfire", new DashboardOptions
                {
                    Authorization = [new HangfireAuthorizationFilter()]
                });
            }

            //migrate db
            if (AppSettings.AspNetCoreEnvironment == "Development")
            {
                using var serviceScope =
                    app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
                {
                    using var context = serviceScope.ServiceProvider.GetRequiredService<MessagingContext>();
                    context.Database.Migrate();
                }
            }
        }
    }
}