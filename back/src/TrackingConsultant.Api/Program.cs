using TrackingConsultant.Application.Interfaces;
using TrackingConsultant.Application.Services;
using TrackingConsultant.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ITrackingConsultationService, TrackingConsultationService>();
builder.Services.AddHttpClient<IOrderTrackingProvider, ShopeeOrderTrackingProvider>(httpClient =>
{
    httpClient.BaseAddress = new Uri("https://spx.com.br/");
    httpClient.Timeout = TimeSpan.FromSeconds(20);
});

var frontendOrigins = builder.Configuration
    .GetSection("FrontendOrigins")
    .Get<string[]>() ?? new[] { "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(frontendOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();
app.Run();
