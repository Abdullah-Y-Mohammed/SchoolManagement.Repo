using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using SchoolManagementAPI.Common;
using SchoolManagementAPI.Security;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ---------- Database ----------
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<SessionContextInterceptor>();
builder.Services.AddDbContext<SchoolDbContext>((sp, options) =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .AddInterceptors(sp.GetRequiredService<SessionContextInterceptor>()));

// ---------- JWT ----------
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
          ?? throw new InvalidOperationException("JWT settings are not configured.");

if (string.IsNullOrWhiteSpace(jwt.Key) || Encoding.UTF8.GetByteCount(jwt.Key) < 32)
    throw new InvalidOperationException("JWT:Key Must be at least 32 bytes.");

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        options.Events = new JwtBearerEvents
        {

            OnTokenValidated = async ctx =>
            {
                var principal = ctx.Principal!;

                if (!int.TryParse(
                        principal.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                        out var userId) ||
                    !byte.TryParse(
                        principal.FindFirst("role_id")?.Value,
                        out var roleId))
                {
                    ctx.Fail("Invalid token.");
                    return;
                }

                var db = ctx.HttpContext.RequestServices
                    .GetRequiredService<SchoolDbContext>();

                var user = await db.Users
                    .AsNoTracking()
                    .Where(u => u.UserId == userId)
                    .Select(u => new
                    {
                        u.RoleId,
                        u.IsActive,
                        u.MustChangePassword
                    })
                    .FirstOrDefaultAsync(ctx.HttpContext.RequestAborted);

                if (user is null || !user.IsActive || user.RoleId != roleId)
                {
                    ctx.Fail("User is inactive or role changed.");
                    return;
                }

                ctx.HttpContext.Items["MustChangePassword"] =
                    user.MustChangePassword;
            }

        };
});

builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddCors(o => o.AddPolicy("web", p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1)
            }));
});


// ---------- Services ----------
builder.Services.AddSingleton<IPasswordService, Pbkdf2PasswordService>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<StageService>();
builder.Services.AddScoped<ISectionService, SectionService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IAcademicYearService, AcademicYearService>();
builder.Services.AddScoped<IAcademicTermService, AcademicTermService>();
builder.Services.AddScoped<IDocumentTypeService, DocumentTypeService>();
builder.Services.AddScoped<IRegistrationDocumentRequirementService, RegistrationDocumentRequirementService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IStudentDocumentService, StudentDocumentService>();
builder.Services.AddScoped<IFeeStructureService, FeeStructureService>();
builder.Services.AddScoped<IFeeService, FeeService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IClassCourseService, ClassCourseService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ICourseOfferingService, CourseOfferingService>();
builder.Services.AddScoped<IStudentCourseEnrollmentService, StudentCourseEnrollmentService>();
builder.Services.AddScoped<ITeacherCourseAssignmentService, TeacherCourseAssignmentService>();
builder.Services.AddScoped<IPeriodService, PeriodService>();
builder.Services.AddScoped<IWeeklyScheduleService, WeeklyScheduleService>(); 
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


var storage = builder.Configuration
    .GetSection("DocumentStorage")
    .Get<DocumentStorageOptions>()
    ?? throw new InvalidOperationException("DocumentStorage section is missing.");

if (string.IsNullOrWhiteSpace(storage.RootPath))
    throw new InvalidOperationException("DocumentStorage:RootPath is required.");

builder.Services.AddSingleton(storage);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        }] = Array.Empty<string>()
    });
});

var app = builder.Build();


var seedPassword = builder.Configuration["Seed:AdminPassword"];
if (!string.IsNullOrWhiteSpace(seedPassword))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SchoolDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordService>();

    if (!await db.Users.AnyAsync())
    {
        var adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == AppRoles.Admin)
                        ?? db.Roles.Add(new Role { Name = AppRoles.Admin }).Entity;

        db.Users.Add(new User
        {
            Username = "admin",
            PasswordHash = hasher.Hash(seedPassword),
            Role = adminRole,
            IsActive = true,
            MustChangePassword = true
        });

        await db.SaveChangesAsync();
    }
}

// ---------- Pipeline ----------
app.UseForwardedHeaders();   // فقط إن كان خلف proxy
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("web");
app.UseRateLimiter();
app.UseAuthentication();

app.Use(async (ctx, next) =>
{
    if (ctx.Items["MustChangePassword"] is true &&
        !ctx.Request.Path.StartsWithSegments("/api/auth/change-password"))
    {
        await Results.Problem(
                title: "Must Change Password First.",
                statusCode: StatusCodes.Status403Forbidden)
            .ExecuteAsync(ctx);
        return;
    }

    await next();
});

app.UseAuthorization();
app.MapControllers();

app.Run();