using DemoApi.Extensions;
using WebApiFramework.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDemoDatabase(builder.Configuration);
builder.Services.AddFramework(builder.Configuration);

var app = builder.Build();
app.InitializeDemoDatabase();
app.UseHttpsRedirection();
app.UseFramework();
app.MapControllers();
app.Run();
