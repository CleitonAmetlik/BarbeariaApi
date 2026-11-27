using Microsoft.AspNetCore.Mvc;

namespace BarbeariaApi.Controllers;

[ApiController]
[Route("")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Index()
    {
        return Ok(new
        {
            api = "Barbearia API",
            arquitetura = "ASP.NET Core MVC (Controllers) + Mock em memória",
            recursos = new[]
            {
                "/barbearias",
                "/barbeiros",
                "/servicos",
                "/clientes",
                "/agendamentos"
            }
        });
    }
}
