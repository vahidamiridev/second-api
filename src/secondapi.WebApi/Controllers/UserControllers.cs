using Microsoft.AspNetCore.Mvc;

namespace secondapi.WebApi.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class UserController : ControllerBase
{
    [HttpGet(Name = "GetUsers")]
    public string GetUsers()
    {
        return "offerbegir.ir";
    }
}