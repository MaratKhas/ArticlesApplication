using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using ArticlesApplication.Services;
using Microsoft.Extensions.WebEncoders;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllersWithViews()
    .AddJsonOptions(options => options.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All));

builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddSingleton<IArticleRepository, InMemoryArticleRepository>();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ArticlesApplication API",
        Version = "v1",
        Description = "Демонстрационный API мини-сервиса публикаций"
    });

    var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ArticlesApplication API v1");
        options.DocumentTitle = "ArticlesApplication — документация API";
    });
}

app.UseRouting();

app.MapStaticAssets();
app.MapControllers();

// Корень → список публикаций.
app.MapGet("/", () => Results.Redirect("/articles")).ExcludeFromDescription();

app.Run();
