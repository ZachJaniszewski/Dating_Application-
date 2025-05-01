using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(builder.Configuration
                 .GetSection("Cors:AllowedOrigins")
                 .Get<string[]>())
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

builder.Services.AddSingleton<IUserIdProvider, NotificationProvider>();

builder.Services.AddSignalR()
       .AddJsonProtocol(o => o.PayloadSerializerOptions.PropertyNamingPolicy = null);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2️⃣  Pipeline order
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("AllowFrontend");
app.UseAuthorization();

// 3️⃣  Endpoints
app.MapControllers();
app.MapHub<TMMDatingAppHub>("/TMMDatingAppHub");

app.Run();
