using Microsoft.EntityFrameworkCore;
using TicketFlow.Services;
using TicketFlowApi.Data;
using TicketFlowApi.Model;
using TicketFlowApi.Repository.Implementation;
using TicketFlowApi.Repository.Interface;
using TicketFlowApi.Services.Implementation;
using TicketFlowApi.Services.Interface;
using TicketFlowApi.Utilities;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>
(options => options.UseSqlite
(builder.Configuration
    .GetConnectionString("DefaultConnection")));

builder.Services.Configure<SmtpMail>
    (builder.Configuration.GetSection("SmtpMail"));
builder.Services.Configure<TelecomeAbode>
    (builder.Configuration.GetSection("SmsSettings:TelecomeAbode"));

var smsProvider = builder.Configuration["SmsSettings:Provider"];
if (smsProvider.Equals("TelecomeAbode", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddHttpClient<ISmsService, TelecomeAbodeSmsService>(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(60);
    });
}

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<ITicketService, TicketService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<IBookingLogRepository, BookingLogRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();