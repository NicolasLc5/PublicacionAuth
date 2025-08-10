using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using PublicacionAuth.Middleware;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Inicializar Firebase (si existe la variable)
var jsonCreds = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS_JSON");
GoogleCredential credential;
using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(jsonCreds)))
{
    credential = GoogleCredential.FromStream(stream);
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<FirebaseAuthMiddleware>();
app.UseAuthorization();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
