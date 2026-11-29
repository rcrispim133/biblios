using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Impl;
using Br.Bibliography.Test.Units.Base;
using Br.Bibliography.Test.Units.Interfaces;
using Br.Bibliography.Web.Controllers.Impl;
using Br.Bibliography.Web.Packets.Impl;

namespace Br.Bibliography.Test.Units.Impl
{
    [TestClass]
    public sealed class UnitCountry : Unit<EntityCountry, PacketCountry, RecordCountry, ControllerCountry>, IUnitCountry
    {
        #region CONSTRUCTORS

        private UnitCountry(ControllerCountry controller, RecordCountry record) : base(controller, record) { }

        private UnitCountry(Context context) : this(ControllerCountry.Factory(context), RecordCountry.Factory()) { }

        public UnitCountry() : this(Context.Factory()) { }

        #endregion
    }
}
