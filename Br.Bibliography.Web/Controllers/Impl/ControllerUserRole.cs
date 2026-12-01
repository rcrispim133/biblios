using Br.Bibliography.Web.Controllers.Interfaces.UserRole;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user/role")]
    public class ControllerUserRole : Base.Controller, IControllerUserRoleFacade { }
}
