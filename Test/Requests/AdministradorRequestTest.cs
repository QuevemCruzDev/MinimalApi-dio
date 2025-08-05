using System.Net;
using System.Text;
using MinimalApi.Dominio.ModelViews;
using MinimalApi.DTOs;
using Test.Helpers;
namespace Test.Request;
using System.Text.Json;

[TestClass]
public class AdministradorRequestTest
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        Setup.ClassInit(testContext);
    }
    [TestCleanup]
    public void ClassCleanup()
    {
        Setup.ClassCleanup();
    }


    [TestMethod]

    public async Task TestarGetSetPropiedades()
    {
        //Arrange
        var loginDTO = new LoginDTO
        {
            Email = "test@test.com",
            Senha = "teste"
        };

       var content = new StringContent(JsonSerializer.Serialize(loginDTO), Encoding.UTF8,  "Application/json");
        //Act
      var response = await Setup.client.PostAsync("/administradores/login", content);

        //Assert
        Console.WriteLine(response.StatusCode);
         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadAsStreamAsync();
        var admLogado = JsonSerializer.Deserialize<AdministradorLogado>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

      
    
        Assert.IsNotNull(admLogado? .Perfil?? "");
        Assert.IsNotNull(admLogado?.Email ?? "");
        Assert.IsNotNull(admLogado?.Token ?? "");


    }

}
