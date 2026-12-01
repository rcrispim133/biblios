using Br.Bibliography.Web.Controllers.Interfaces.UserClaim;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user/claim")]
    public class ControllerUserClaim : Base.Controller, IControllerUserClaimFacade { }
}
