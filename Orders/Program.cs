using Microsoft.EntityFrameworkCore;
using Orders.Data;
using Orders.Clients;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using order.clients;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<OrdersDbContext>(opt => opt.UseSqlServer(cs));


builder.Services.AddHttpClient<CartClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5239"); 
});

builder.Services.AddHttpClient<WalletClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5232"); 
});

builder.Services.AddHttpClient<ProfileClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5011"); 
});
builder.Services.AddHttpClient<ProductClient>(c =>
{
    c.BaseAddress = new Uri("http://localhost:5022");
});
builder.Services.AddHttpClient<EmailClient>(c =>
{
    c.BaseAddress = new Uri("http://localhost:5112");
});


builder.Services.AddControllers();

builder.Services.AddCors(o => o.AddPolicy("Gateway", p => p.WithOrigins("http://localhost:5454").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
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


builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
            )
        };
    });

builder.Services.AddAuthorization();


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("Gateway");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();