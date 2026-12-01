using Br.Bibliography.Web.Controllers.Interfaces.Role;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/role")]
    public class ControllerRole : Base.Controller, IControllerRoleFacade { }
}
