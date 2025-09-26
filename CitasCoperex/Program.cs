using CitasCoperex.Hubs;
using CitasCoperex.Mapper;
using CitasCoperex.Models;
using CitasCoperex.Services.CitaServices;
using CitasCoperex.Services.EmailService;
using CitasCoperex.Services.FormularioServices;
using CitasCoperex.Services.HorarioServices;
using CitasCoperex.Services.NotificationServices;
using CitasCoperex.Utilidades.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Tus servicios
builder.Services.AddScoped<IDisponibilidadHorarioService, DisponibilidadHorarioService>();
builder.Services.AddScoped<ICitaCompletaService, CitaCompletaService>();
builder.Services.AddScoped<IDisponibilidadNotificationService, DisponibilidadNotificationService>();
builder.Services.AddScoped<IFormularioGeneradoService, FormularioGeneradoService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICuiValidator, CuiValidator>();

builder.Services.AddDbContext<CitasCoperexContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CitasCoperexCon")));

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<VendedorReadDto>());
builder.Services.AddSignalR();

var app = builder.Build();

app.UseExceptionHandler("/Error");
app.UseHsts();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.MapHub<DisponibilidadHub>("/disponibilidadHub");

app.Run();