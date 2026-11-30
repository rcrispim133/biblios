using Br.Bibliography.Model.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Interfaces;

namespace Br.Bibliography.Web.Controllers.Interfaces
{
    public interface IControllerUserClaim : IController<EntityUserClaim, IPacketUserClaim>
    {
    }
}
