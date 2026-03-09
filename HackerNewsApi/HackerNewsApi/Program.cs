using HackerNewsApi.BackgroundServices;
using HackerNewsApi.Infrastructure;
using HackerNewsApi.Services;
using HackerNewsApi.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<CacheSettings>(builder.Configuration.GetSection("CacheSettings"));

var cacheSettings = builder.Configuration.GetSection("CacheSettings").Get<CacheSettings>() ?? new CacheSettings();

builder.Services.AddMemoryCache();

builder.Services.AddSingleton(_ => new SemaphoreSlim(cacheSettings.MaxParallelRequests, cacheSettings.MaxParallelRequests));

builder.Services.AddTransient<ThrottlingDelegationHandler>();

builder.Services.AddHttpClient<IHackerNewsApiClient, HackerNewsApiClient>(cl =>
{
    cl.BaseAddress = new Uri(builder.Configuration["HackerNews:BaseUrl"]!);
    cl.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue<int>("HackerNews:TimeoutSeconds", 10));
}).AddHttpMessageHandler<ThrottlingDelegationHandler>();

// Add services to the container.

builder.Services.AddScoped<IHackerNewsService, HackerNewsService>();
builder.Services.AddHostedService<CacheWarmupService>();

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
