var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();


app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
});

app.UseDefaultFiles(new DefaultFilesOptions
{
    DefaultFileNames = ["Index.html"]
});

app.UseRouting();

app.Run();