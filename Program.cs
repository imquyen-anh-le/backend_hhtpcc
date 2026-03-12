
using QuanLyThuPhiChungCu.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
builder.Services.AddScoped<IBillsRepo,BillsRepo>();
builder.Services.AddScoped<IUsersRepo, UsersRepo>();
builder.Services.AddScoped<ITenantApartmentsRepo, TenantApartmentsRepo>();
builder.Services.AddScoped<IServicePricesRepo, ServicePricesRepo>();
builder.Services.AddScoped<IPaymentsRepo, PaymentsRepo>();
builder.Services.AddScoped<IDebtsRepo, DebtsRepo>();
builder.Services.AddScoped<IComplaintsRepo, ComplaintsRepo>();
builder.Services.AddScoped<IBillAdditionalFeesRepo, BillAdditionalFeesRepo>();
builder.Services.AddScoped<IApartmentsRepo, ApartmentsRepo>();
builder.Services.AddScoped<IAdditionalFeesRepo, AdditionalFeesRepo>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500") // Domain FE của bạn
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // QUAN TRỌNG: cho phép gửi credentials
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
