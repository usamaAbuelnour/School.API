using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using School.API.Data;
using School.API.Mappings;
using School.API.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddNewtonsoftJson();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSwaggerGen(options =>
{
  options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
  {
    Name = "Authorization",
    Type = SecuritySchemeType.Http,
    Scheme = "Bearer",
    BearerFormat = "JWT",
    In = ParameterLocation.Header,
    Description = "Enter: Bearer {your JWT token}"
  });

  options.AddSecurityRequirement(new OpenApiSecurityRequirement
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







builder.Services.AddDbContext<SchoolDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolDb")));

builder.Services.AddDbContext<SchoolAuthDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolDb")));

builder.Services.AddIdentityCore<IdentityUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<SchoolAuthDbContext>();

builder.Services.Configure<IdentityOptions>(options =>
{
  options.Password.RequireDigit = false;
  options.Password.RequireLowercase = false;
  options.Password.RequireUppercase = false;
  options.Password.RequireNonAlphanumeric = false;

  options.User.RequireUniqueEmail = true;
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new()
{
  IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!))
  ,
  ValidateAudience = false,
  ValidateIssuer = false,
  ClockSkew = TimeSpan.Zero
});

builder.Services.AddAutoMapper(typeof(StudentProfile));

builder.Services.AddScoped<StudentsService>();
builder.Services.AddScoped<CoursesService>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddHttpContextAccessor();


builder.Services.AddCors(options => options.AddDefaultPolicy(
  policy => policy.WithOrigins(builder.Configuration["AllowedCorsOrigins"]!).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));


var app = builder.Build();

// Create the super admin account
using var scope = app.Services.CreateScope();
{
  var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

  var existingSuperAdmin = await userManager.FindByNameAsync(builder.Configuration["SuperAdminCredentials:UserName"]!);

  if (existingSuperAdmin is null)
  {
    var superAdminAccount = new IdentityUser() { UserName = builder.Configuration["SuperAdminCredentials:UserName"], Email = builder.Configuration["SuperAdminCredentials:Email"] };

    await userManager.CreateAsync(superAdminAccount, builder.Configuration["SuperAdminCredentials:Password"]!);

    await userManager.AddToRoleAsync(superAdminAccount, "SuperAdmin");
  }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
