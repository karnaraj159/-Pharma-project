using Backend.Data;
using Backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .WithOrigins("http://localhost:5173", "http://localhost:5174");
    });
});

builder.Services.AddSingleton<JsonFileStore>(sp =>
{
    var env = sp.GetRequiredService<IHostEnvironment>();
    var dataDir = Path.Combine(env.ContentRootPath, "Data");
    return new JsonFileStore(dataDir);
});

builder.Services.AddSingleton<MedicineService>();
builder.Services.AddSingleton<SalesService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();

app.MapControllers();

app.Run();

