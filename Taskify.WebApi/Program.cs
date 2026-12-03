var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddTaskifyWebApiServices();

builder.Services.AddControllers();

// Add OpenAPI
builder.Services.AddTaskifyWebApiOpenApi();

// Add HttpJsonOptions 
builder.Services.AddTaskifyWebApiHttpJsonOptions();

// Configure routing to use lowercase URLs and query strings
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
        options.RoutePrefix = string.Empty; // Serve Swagger at the app's root
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
