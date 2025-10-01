var builder = WebApplication.CreateBuilder(args);

 
builder.Services.AddRazorPages();


var apiUrl = builder.Configuration["EmailSettings:ApiUrl"]??"".ToString();
builder.Services.AddHttpClient("ppaApiClient", client =>
{
    client.BaseAddress = new Uri(apiUrl);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
   
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
