using CitasCoperex.Hubs;
using CitasCoperex.Mapper;
using CitasCoperex.Models;
using CitasCoperex.Services.AnalisisEncuestaServices;
using CitasCoperex.Services.AuthorizationServices;
using CitasCoperex.Services.CitaServices;
using CitasCoperex.Services.DepartamentoService;
using CitasCoperex.Services.DepartamentoServices;
using CitasCoperex.Services.EmailService;
using CitasCoperex.Services.EncuestaServices;
using CitasCoperex.Services.EncuestasServices;
using CitasCoperex.Services.FormularioServices;
using CitasCoperex.Services.GeneroServices;
using CitasCoperex.Services.HorarioServices;
using CitasCoperex.Services.LoginServices;
using CitasCoperex.Services.MunicipioServices;
using CitasCoperex.Services.NacionalidadServices;
using CitasCoperex.Services.NotificationServices;
using CitasCoperex.Services.OpcionRespuestaCondicionService;
using CitasCoperex.Services.OpcionRespuestaServices;
using CitasCoperex.Services.PreguntasServices;
using CitasCoperex.Services.RespuestaDetalleServices;
using CitasCoperex.Services.RespuestaEncuestaService;
using CitasCoperex.Services.RespuestaEncuestaServices;
using CitasCoperex.Services.RespuestaMultipleServices;
using CitasCoperex.Services.TipoIdentificacionService;
using CitasCoperex.Services.TipoIdentificacionServices;
using CitasCoperex.Services.TipoPreguntaServices;
using CitasCoperex.Services.UsuarioServices;
using CitasCoperex.Utilidades.Validators;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options =>
    {
        options.DetailedErrors = true; // Útil para desarrollo
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Tus servicios
builder.Services.AddScoped<IDisponibilidadHorarioService, DisponibilidadHorarioService>();
builder.Services.AddScoped<ICitaCompletaService, CitaCompletaService>();
builder.Services.AddScoped<IDisponibilidadNotificationService, DisponibilidadNotificationService>();
builder.Services.AddScoped<IFormularioGeneradoService, FormularioGeneradoService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICuiValidator, CuiValidator>();
builder.Services.AddScoped<IGeneroServices, SGeneroServices>();
builder.Services.AddScoped<INacionalidadService, SNacionalidadServices>();
builder.Services.AddScoped<IDepartamenteServices, SDepartamentoServices>();
builder.Services.AddScoped<IMunicipioServices, SMunicipioServices>();
builder.Services.AddScoped<ITipoIdentificacionServices, STipoIdentificacionServices>();
builder.Services.AddScoped<IEncuestaServices, SEncuestaServices>();
builder.Services.AddScoped<ITipoPreguntaServices, STipoPreguntaServices>();
builder.Services.AddScoped<IPreguntasServices, SPreguntaServices>();
builder.Services.AddScoped<IOpcionRespuestaServices, SOpcionRespuestaServices>();
builder.Services.AddScoped<IRespuestaDetalleServices, SRespuestaDetalleServices>();
builder.Services.AddScoped<IRespuestaEncuestaServices, SRespuestaEncuestaServices>();
builder.Services.AddScoped<IRespuestaMultipleServices, SRespuestaMultipleServices>();
builder.Services.AddScoped<IRespuestaEncuestaService, SRespuestaEncuestaService>();
builder.Services.AddScoped<IOpcionRespuestaCondicionService, SOpcionRespuestaCondicionService>();
builder.Services.AddTransient<IAnalisisEncuestaService, SAnalisisEncuestaService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<CustomAuthenticationStateProvider>();

builder.Services.AddScoped<IRoleAuthorizationService, RoleAuthorizationService>();
builder.Services.AddScoped<IUsuarioService, SUsuarioServices>();
builder.Services.AddMudServices();
builder.Services.AddRadzenComponents();

builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
    provider.GetRequiredService<CustomAuthenticationStateProvider>());

builder.Services.AddDbContextFactory<CitasCoperexContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CitasCoperexCon")));

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<VendedorReadDto>());

// ⚠️ IMPORTANTE: Configurar SignalR con opciones para WebSockets
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true; // Para debugging
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

// Configuración para desarrollo vs producción
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// ⚠️ CRÍTICO: El orden correcto del middleware
app.UseRouting();

// ⚠️ WebSockets debe ir DESPUÉS de UseRouting pero ANTES de UseAuthentication
app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(120)
});

app.UseAuthentication();
app.UseAuthorization();

// Mapeo de endpoints
app.MapBlazorHub();
app.MapHub<DisponibilidadHub>("/disponibilidadHub");
app.MapFallbackToPage("/_Host");

app.Run();
