
//Service container. här sätts olika tjänster upp som kan användas i applikationen och konfigurerar även hur dessa skall fungera.
var builder = WebApplication.CreateBuilder(args);

//här anger vi att det här är en ASP .NET Core Web API applikation med controllers som vi ska använda för att hantera HTTP-förfrågningar.
builder.Services.AddControllers();


//Bygger applikationen med de tjänster och middleware som har konfigurerats i builder-objektet. request pipeline. som ett stort rör där förfrågningar flödar genom olika steg innan de når sin controllers.
var app = builder.Build();


//En central sak som måste läggas till i en Web API applikation är routing. Routing bestämmer hur inkommande HTTP-förfrågningar matchas till specifika controllers och actions.
app.UseRouting();
app.UseEndpoints(endpoints => { endpoints.MapControllers(); }); 

app.Run();
