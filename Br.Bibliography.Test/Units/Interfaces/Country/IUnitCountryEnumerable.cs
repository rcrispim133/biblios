using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Interfaces;
using Br.Bibliography.Test.Units.Base;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Interfaces;

namespace Br.Bibliography.Test.Units.Interfaces.Country
{
    public interface IUnitCountryEnumerable : IUnitEnumerable<EntityCountry, IPacketCountry, IRecordCountry, IControllerCountry>
    {
    }
}
