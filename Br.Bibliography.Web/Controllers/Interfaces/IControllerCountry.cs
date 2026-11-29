using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Interfaces.Locals;

namespace Br.Bibliography.Web.Controllers.Interfaces
{
    public interface IControllerCountry : IController<EntityCountry, IPacketCountry>
    {
    }
}
