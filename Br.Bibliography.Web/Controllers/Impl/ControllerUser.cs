using Br.Bibliography.Web.Controllers.Interfaces.User;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user")]
    public class ControllerUser : Base.Controller, IControllerUserFacade { }
}
