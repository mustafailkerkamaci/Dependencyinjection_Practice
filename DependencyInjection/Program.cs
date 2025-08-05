using DependencyInjection.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<ITeacherService, TeacherService>(); //Ne zaman bir ITeacherService nesnesine ihtiyaç duyulsa, bir TeacherService nesnesi oluştur
// Add services to the container.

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
