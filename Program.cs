using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TurfBooking.BLL;
using TurfBooking.DAL;
using TurfBooking.DAL.EF;
using TurfBooking.DAL.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDal(builder.Configuration);
builder.Services.AddBll();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    if (!await db.Turfs.AnyAsync())
    {
        db.Turfs.Add(new Turf
        {
            Name = "Pacific Ground",
            Location = builder.Configuration["InitialTurf:Location"] ?? "Set location",
            Description = "Single turf booking facility",
            PricePerHour = 1000,
            Capacity = 22
        });
    }

    var email = builder.Configuration["InitialOwner:Email"];
    var password = builder.Configuration["InitialOwner:Password"];

    if (!string.IsNullOrWhiteSpace(email) &&
        !string.IsNullOrWhiteSpace(password) &&
        !await db.Users.AnyAsync(user => user.Email == email.ToLower()))
    {
        var owner = new User
        {
            FullName = builder.Configuration["InitialOwner:FullName"] ?? "Pacific Ground Owner",
            Email = email.ToLower(),
            Phone = builder.Configuration["InitialOwner:Phone"] ?? string.Empty,
            Role = Roles.TurfOwner
        };

        owner.PasswordHash = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<User>>()
            .HashPassword(owner, password);

        db.Users.Add(owner);
        db.OwnerProfiles.Add(new OwnerProfile
        {
            UserId = owner.UserId,
            BusinessName = "Pacific Ground",
            ContactNumber = owner.Phone
        });
    }

    await db.SaveChangesAsync();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
