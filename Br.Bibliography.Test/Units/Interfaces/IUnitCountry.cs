using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Impl;
using Br.Bibliography.Test.Units.Base;
using Br.Bibliography.Web.Controllers.Impl;
using Br.Bibliography.Web.Packets.Impl;

namespace Br.Bibliography.Test.Units.Interfaces
{
    public interface IUnitCountry : IUnit<EntityCountry, PacketCountry, RecordCountry, ControllerCountry>
    {
    }
}
