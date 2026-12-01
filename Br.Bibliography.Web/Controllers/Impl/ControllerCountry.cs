using Br.Bibliography.Web.Controllers.Interfaces.Country;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/country")]
    public class ControllerCountry : Base.Controller, IControllerCountryFacade { }
}
