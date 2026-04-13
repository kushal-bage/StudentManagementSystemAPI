using Microsoft.AspNetCore.Mvc;
using StudentManagementSystemAPI.Models;

[ApiController]
[Route("api/[controller]")]
public class AuthReactController : ControllerBase
{

    [HttpPost("login")]
    public IActionResult Login(LoginModel model)
    {
        if (model.Email == "admin@gmail.com" && model.Password == "123456")
        {
            return Ok(new { token = "abcd123456" });
        }

        return Unauthorized();
    }

}