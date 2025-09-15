var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.WebApi>("webapi");

//builder.AddProject<Projects.AI_Console>("ai-console");

builder.Build().Run();
