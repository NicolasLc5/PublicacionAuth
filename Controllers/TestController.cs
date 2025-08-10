using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PublicacionAuth.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("secure")]
        [Authorize] // Esto requiere que haya un usuario autenticado
        public IActionResult SecureEndpoint()
        {
            return Ok(new
            {
                message = "Acceso concedido ✅",
                userId = User.Identity?.Name
            });
        }

        [HttpGet("public")]
        public IActionResult PublicEndpoint()
        {
            return Ok(new
            {
                message = "Este endpoint es público 🌍"
            });
        }
    }
}
