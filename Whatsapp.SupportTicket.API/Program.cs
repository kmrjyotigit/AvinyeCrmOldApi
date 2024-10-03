using Whatsapp.SupportTicket.API;
using Whatsapp.SupportTicket.API.Interface;
using Whatsapp.SupportTicket.API.Service;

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
builder.Services.AddScoped<ICreateTicketService, CreateTicketService>();
builder.Services.AddScoped<IWhatsappDbContext, WhatsappDbContext>();
builder.Services.Configure<MongoDatabaseConnection>(
    builder.Configuration.GetSection("mongoDatabaseBase"));
builder.Services.AddMemoryCache();
var app = builder.Build();

// Configure the HTTP request pipeline.

    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseCors("AllowOrigin");
app.UseAuthorization();

app.MapControllers();

app.Run();
