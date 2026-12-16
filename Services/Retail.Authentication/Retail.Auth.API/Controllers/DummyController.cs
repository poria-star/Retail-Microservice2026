using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Retail.Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DummyController : ControllerBase
    {
        public void Show()
        {
            int d = 8 + 9+7+6+4;
            d= d ;
        }
    }
}
