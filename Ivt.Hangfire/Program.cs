using Hangfire;
using Hangfire.Mongo;
using Hangfire.Mongo.Migration.Strategies;
using Hangfire.Mongo.Migration.Strategies.Backup;
using HangfireBasicAuthenticationFilter;
using Ivt.Hangfire.Domain.Entity.DB;
using Ivt.Hangfire.Interface;
using Ivt.Hangfire.Service;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

var mongoUrlBuilder = new MongoUrlBuilder("mongodb+srv://CrmSoft2024:duvZUbaiEX2Lp0Qt@xtremesoftwares.zl3ivpf.mongodb.net/hangefire?retryWrites=true&w=majority&appName=XtremeSoftwares");
var mongoClient = new MongoClient(mongoUrlBuilder.ToMongoUrl());
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseMongoStorage(mongoClient, mongoUrlBuilder.DatabaseName, new MongoStorageOptions
{
    MigrationOptions = new MongoMigrationOptions
    {
        MigrationStrategy = new MigrateMongoMigrationStrategy(),
        BackupStrategy = new CollectionMongoBackupStrategy()
    },
    Prefix = "hangfire.mongo",
    CheckConnection = false
}));
builder.Services.AddTransient<ICrMDbContext, CrmDbContext>();
builder.Services.AddTransient<ICreateTicketService, CreateTicketService>();
builder.Services.Configure<MongoDatabaseConnection>(
    builder.Configuration.GetSection("mongoDatabaseBase"));
builder.Services.AddHangfireServer();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure the HTTP request pipeline.

    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    //AppPath = "" //The path for the Back To Site link. Set to null in order to hide the Back To  Site link.
    DashboardTitle = "My Website",
    Authorization = new[]
    {
        new HangfireCustomBasicAuthenticationFilter{
            User = builder.Configuration.GetSection("HangfireSettings:UserName").Value,
            Pass = builder.Configuration.GetSection("HangfireSettings:Password").Value
        }
    }
});

app.UseAuthorization();

app.MapControllers();

app.Run();

