using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Testing.Records.Impl;
using Br.Bibliography.Testing.Units.Base;
using Br.Bibliography.Web.Controllers.Impl;
using Br.Bibliography.Web.Packets.Impl.Locals;

namespace Br.Bibliography.Testing.Units.Interfaces
{
    public interface IUnitCountry : IUnit<EntityCountry, PacketCountry, RecordCountry, ControllerCountry>
    {
    }
}
