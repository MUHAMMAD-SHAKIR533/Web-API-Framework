
using WebApiFramework.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddFramework(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseFramework();

app.MapControllers();

app.Run();
