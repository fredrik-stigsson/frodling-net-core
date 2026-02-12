using System.Net;
using System.IO.Compression;
using Microsoft.AspNetCore.Authentication;
using Annytab.Frodling.Middleware;
using Annytab.Frodling.Options;
using Annytab.Frodling.Services;
using Microsoft.AspNetCore.ResponseCompression;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

using Annytab.Frodling.Fortnox;

// Create a builder
var builder = WebApplication.CreateBuilder(args);

// Add cache
builder.Services.AddDistributedMemoryCache();
if (builder.Configuration.GetSection("ShopOptions")["RedisConnectionString"] != "") {
    builder.Services.AddStackExchangeRedisCache(options => {
        options.Configuration = builder.Configuration.GetSection("ShopOptions")["RedisConnectionString"];
        options.InstanceName = "Frodling:";
    });
}

// // Add cors
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AnyOrigin", builder => builder.AllowAnyOrigin());
// });

// Add the session service
builder.Services.AddSession(options => {

    // Set session options
    options.IdleTimeout = TimeSpan.FromMinutes(20d);
    options.Cookie.Name = ".Frodling";
    options.Cookie.Path = "/";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// Add options
builder.Services.Configure<MongoDatabaseOptions>(builder.Configuration.GetSection("MongoDatabaseOptions"));
builder.Services.Configure<ShopOptions>(builder.Configuration.GetSection("ShopOptions"));

// Add Authentication
builder.Services.AddAuthentication()
.AddCookie("Administrator", options =>
{
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    options.Cookie.MaxAge = TimeSpan.FromDays(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.AccessDeniedPath = "/fel/401";
    options.LoginPath = "/admin/auth/login";
})
.AddCookie("Customer", options =>
{
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    options.Cookie.MaxAge = TimeSpan.FromDays(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.AccessDeniedPath = "/fel/401";
    options.LoginPath = "/kund/inloggning";
})
.AddScheme<AuthenticationSchemeOptions, BasicAuthenticationMiddleware>("ApiAuthentication", null);

// Add clients
builder.Services.AddHttpClient("default").ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AutomaticDecompression = DecompressionMethods.Brotli | DecompressionMethods.GZip | DecompressionMethods.Deflate });
builder.Services.AddHttpClient<FortnoxClient>().ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AutomaticDecompression = DecompressionMethods.Brotli | DecompressionMethods.GZip | DecompressionMethods.Deflate });

// Add response compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Optimal;
});

// Add Hsts
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromMinutes(5);
});

// Add controllers with views
builder.Services.AddControllersWithViews();

// Add services
builder.Services.AddSingleton<MongoService>();
builder.Services.AddScoped<LanguageService>();
builder.Services.AddScoped<CommonService>();
builder.Services.AddScoped<AdministratorService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<PurchaseOrderService>();
builder.Services.AddScoped<ReturnRequestService>();
builder.Services.AddScoped<PayPalService>();
builder.Services.AddScoped<FortnoxService>();

// Build the application
var app = builder.Build();

// Use error handling
if (!app.Environment.IsDevelopment()) {

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseStatusCodePagesWithReExecute("/fel/{0}");
    app.UseHsts();
}
else {
    // Use when you want to debug in production
    app.UseDeveloperExceptionPage();
}

// Register serializers for MongoDB
BsonSerializer.RegisterSerializer(typeof(decimal), new DecimalSerializer(BsonType.Decimal128));
BsonSerializer.RegisterSerializer(typeof(decimal?), new NullableSerializer<decimal>(new DecimalSerializer(BsonType.Decimal128)));

// Use static files
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Cache static files for 365 days
        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=25920000");
    }
});

// Use sessions
app.UseSession();

// Use routing
app.UseRouting();

// Use CORS
//app.UseCors();

// Use authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Use response compression
app.UseResponseCompression();

// Add controller attribute routing
app.MapControllers();

// Start the application
app.Run();
