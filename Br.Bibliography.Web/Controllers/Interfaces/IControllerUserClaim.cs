using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Interfaces.Identity;

namespace Br.Bibliography.Web.Controllers.Interfaces
{
    public interface IControllerUserClaim : IController<EntityUserClaim, IPacketUserClaim>
    {
    }
}
