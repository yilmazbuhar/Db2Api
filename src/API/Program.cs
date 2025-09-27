using db2api.API;
using Tb.ExceptionHandling;
using Tb.Log.RequestResponseLogging;

var builder = WebApplication.CreateBuilder(args);

var app = builder
    .BuildTbApplication()
    .Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRequestResponseLogger();
app.UseGlobalExceptionHandler();
app.UseRouting();
app.UseCors();

app.UseAuthorization();
app.MapControllers();

app.Run();
