using Br.Bibliography.Web.Controllers.Interfaces.UserLogin;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user/login")]
    public class ControllerUserLogin : Base.Controller, IControllerUserLoginFacade { }
}
