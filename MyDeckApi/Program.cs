using MyDeckApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure settings
builder.Services.Configure<DeckSettings>(builder.Configuration.GetSection("DeckSettings"));

// Add services to the container
builder.Services.AddSingleton<IDeckService, DeckService>();
builder.Services.AddHostedService<DeckExpirationService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "My Deck API",
        Version = "v1",
        Description = "A web API that provides access to a standard 52-card deck with operations to create shuffled decks, draw cards, query remaining cards, reshuffle, and discard decks."
    });

    // Enable XML comments for Swagger documentation
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

// Make Program class accessible to integration tests
public partial class Program { }
