using System.Globalization;
using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var ethiopianCulture = (CultureInfo)CultureInfo.GetCultureInfo("en-US").Clone();
ethiopianCulture.NumberFormat.CurrencySymbol = "ETB ";
ethiopianCulture.NumberFormat.CurrencyPositivePattern = 2; // "ETB 1,250.00"
ethiopianCulture.NumberFormat.CurrencyNegativePattern = 2; // "ETB -1,250.00"

CultureInfo.DefaultThreadCurrentCulture = ethiopianCulture;
CultureInfo.DefaultThreadCurrentUICulture = ethiopianCulture;

var builder = WebApplication.CreateBuilder(args);

// Database 
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=hospital.db"));


//Login
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";        // where to send anonymous users
        options.AccessDeniedPath = "/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole(AppRoles.Admin));

    // Clinical staff: view/manage patients, appointments, admissions.
    options.AddPolicy("ClinicalAccess", policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.DepartmentHead, AppRoles.Doctor, AppRoles.Nurse, AppRoles.Receptionist));

    // Patients: clinical staff + lab (lab needs read access for test context).
    options.AddPolicy("PatientsAccess", policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.DepartmentHead, AppRoles.Doctor, AppRoles.Nurse, AppRoles.Receptionist, AppRoles.LabTechnician, AppRoles.LabSupervisor));

    // Patient registration is receptionist/front-desk + admin.
    options.AddPolicy("PatientRegistration", policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Receptionist));

    // Billing is handled by reception/admin.
    options.AddPolicy("FinanceAccess", policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Receptionist));

    // Reports: admin sees everything; dept heads see their dept; lab sees lab reports.
    options.AddPolicy("ReportsAccess", policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.DepartmentHead, AppRoles.LabTechnician, AppRoles.LabSupervisor));

    // Lab: lab techs process; doctors/dept heads can view/order.
    options.AddPolicy("LabAccess", policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.LabTechnician, AppRoles.LabSupervisor, AppRoles.DepartmentHead, AppRoles.Doctor));

    options.AddPolicy("LabProcess", policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.LabTechnician, AppRoles.LabSupervisor));

    // Doctors directory: admin manages; clinical staff can view.
    options.AddPolicy("DoctorsAccess", policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.DepartmentHead, AppRoles.Doctor, AppRoles.Nurse, AppRoles.Receptionist));

    options.AddPolicy("DoctorsManage", policy =>
        policy.RequireRole(AppRoles.Admin));
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Login");
    options.Conventions.AllowAnonymousToPage("/AccessDenied");

    // Admin-only management
    options.Conventions.AuthorizeFolder("/Users", "AdminOnly");
    options.Conventions.AuthorizePage("/Departments/Create", "AdminOnly");
    options.Conventions.AuthorizePage("/Departments/Edit", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Doctors", "DoctorsAccess");
    options.Conventions.AuthorizePage("/Doctors/Create", "DoctorsManage");
    options.Conventions.AuthorizePage("/Doctors/Edit", "DoctorsManage");

    // Clinical operations
    options.Conventions.AuthorizeFolder("/Appointments", "ClinicalAccess");
    options.Conventions.AuthorizeFolder("/Admissions", "ClinicalAccess");
    options.Conventions.AuthorizeFolder("/Patients", "PatientsAccess");
    options.Conventions.AuthorizePage("/Patients/Create", "PatientRegistration");
    options.Conventions.AuthorizePage("/Patients/Edit", "PatientRegistration");

    // Finance & Reporting
    options.Conventions.AuthorizeFolder("/Billing", "FinanceAccess");
    options.Conventions.AuthorizeFolder("/Reports", "ReportsAccess");

    // Laboratory
    options.Conventions.AuthorizeFolder("/LabTests", "LabAccess");
    options.Conventions.AuthorizePage("/LabTests/Edit", "LabProcess");
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();   // applies any pending migrations
    DbInitializer.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(ethiopianCulture),
    SupportedCultures = [ethiopianCulture],
    SupportedUICultures = [ethiopianCulture]
});
app.UseRouting();

app.UseAuthentication();   // MUST come before UseAuthorization
app.UseAuthorization();

app.MapRazorPages();

app.Run();
