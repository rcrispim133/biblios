using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Testing.Records.Impl;
using Br.Bibliography.Testing.Units.Base;
using Br.Bibliography.Testing.Units.Interfaces;
using Br.Bibliography.Web.Controllers.Impl;
using Br.Bibliography.Web.Packets.Impl.Locals;

namespace Br.Bibliography.Testing.Units.Impl
{
    public class UnitCountry : Unit<EntityCountry, PacketCountry, RecordCountry, ControllerCountry>, IUnitCountry
    {
        public UnitCountry(ControllerCountry controller, RecordCountry record) : base(controller)
        {
            Controller = controller;
            Record = record;
        }

        public override ControllerCountry Controller { get; init; }

        public override RecordCountry Record { get; init; }
    }
}
