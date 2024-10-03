// var builder = DistributedApplication.CreateBuilder(args);
//
// builder.Build().Run();

using Projects;

var builder = DistributedApplication.CreateBuilder(args);


var api = builder.AddProject<AvinyeCrm_Support_Api>("aspireapi");

builder.AddProject<Projects.AvinyeCrm_Support_Api>("aspireapp")
    .WithReference(api);
    //.WithReference(cache);


builder.Build().Run();
