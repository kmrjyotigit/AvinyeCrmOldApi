

using Whatsapp.MessageService.API;
using Whatsapp.MessageService.API.Interface;
using Whatsapp.MessageService.API.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowOrigin",
        builder => builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});
builder.Services.AddScoped<ICreateMessageService, CreateMessageService>();
builder.Services.AddScoped<IWhatsappDbContext, WhatsappDbContext>();
builder.Services.Configure<MongoDatabaseConnection>(
    builder.Configuration.GetSection("mongoDatabaseBase"));
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseCors("AllowOrigin");
app.UseAuthorization();

app.MapControllers();

app.Run();
