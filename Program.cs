var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

//Metodo basico pra tratar login usanodo LoginDTO
app.MapPost("/login", (MinimalApi.DTOs.LoginDTO loginDTO) =>
{
    if (loginDTO.Email == "admin@teste.com" && loginDTO.Senha == "123456")
    {
        return Results.Ok("Login bem altorizado");
    }
    else
    {
        return Results.Unauthorized();
    }
});
app.Run();


//Classe loginDTO respnsavel por validar o login
public class LoginDTO
{
    public string Email { get; set; } = default!;
    public string Senha { get; set; } = default!;
}



