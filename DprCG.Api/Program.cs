

using DprCG.Repository.Container;
using Microsoft.OpenApi.Models;
using DprCG.Repository.Container;
using DprCG.Repository.Factory;
//using DprCG.Repository.Repositories.Interfaces;
//using DprCG.Repository.Repositories.Repository;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);



AppDomain.CurrentDomain.FirstChanceException += (sender, e) =>
{
    if (e.Exception is ReflectionTypeLoadException rtl)
    {
        Console.WriteLine("===== ReflectionTypeLoadException =====");
        foreach (var ex in rtl.LoaderExceptions)
        {
            Console.WriteLine(ex.GetType().FullName);
            Console.WriteLine(ex.Message);
            Console.WriteLine("----------------------------------");
        }
    }
};


// Controllers
builder.Services.AddControllers();
// 🔍 Print the connection string being used
var conn = builder.Configuration.GetConnectionString("DBconnectionDprCG");
Console.WriteLine("==== DB CONNECTION STRING ====");
Console.WriteLine(conn);
Console.WriteLine("==============================");

// 🔥 SINGLE LINE — SAME AS ECLIP
builder.Services.AddCustomContainer(builder.Configuration);

// Swagger
//builder.Services.AddOpenApi();
// ✅ Add Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Title = "DprCG API",
//        Version = "v1"
//    });
//});

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

builder.Services.AddOpenApi();
// 🆕 --- START: Updated Swagger Section ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DprCG API",
        Version = "v1",
        Description = "API documentation for DprCG project"
    });

    // 🆕 Added Swagger JWT Authorization Configuration
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer {your token}' below.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
// 🆕 --- END: Updated Swagger Section ---

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        policyBuilder => policyBuilder.AllowAnyOrigin()
                                      .AllowAnyMethod()
                                      .AllowAnyHeader());
});

// Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
//builder.WebHost.UseWebRoot("wwwroot");
//builder.Services.AddSingleton<ErrorLog>();
builder.Services.AddLogging();
var app = builder.Build();

// ✅ Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DprCG API v1");
        c.RoutePrefix = string.Empty; // Optional: Swagger UI at root
    });
}

else if(app.Environment.IsStaging())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DprCG API v1");
        c.RoutePrefix = string.Empty; // Optional: Swagger UI at root
    });
}
else if(app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DprCG API v1");
        c.RoutePrefix = string.Empty; // Optional: Swagger UI at root
    });
}




app.UseStaticFiles();
app.UseRouting();

// 🧩 Modified: Enable Swagger in all environments (simplified)
//app.UseSwagger();
//app.UseSwaggerUI(c =>
//{
//    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Out Door Media API v1");
//    c.RoutePrefix = string.Empty;
//});

app.UseCors("AllowAllOrigins");
app.UseHttpsRedirection();
app.UseSession();
app.UseAuthorization();
try
{
    app.MapControllers();
}
catch (ReflectionTypeLoadException ex)
{
    foreach (var loaderEx in ex.LoaderExceptions)
    {
        Console.WriteLine(loaderEx?.Message);
        Console.WriteLine(loaderEx?.StackTrace);
    }
    throw;
}

app.Run();
