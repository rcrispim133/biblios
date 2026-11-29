using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Impl;
using Br.Bibliography.Test.Records.Interfaces;
using Br.Bibliography.Test.Units.Base;
using Br.Bibliography.Test.Units.Interfaces;
using Br.Bibliography.Web.Controllers.Impl;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Interfaces;

namespace Br.Bibliography.Test.Units.Impl
{
    [TestClass]
    public sealed class UnitCountry : Unit<EntityCountry, IPacketCountry, IRecordCountry, IControllerCountry>, IUnitCountry
    {
        #region CONSTRUCTORS

        private UnitCountry(IControllerCountry controller, IRecordCountry record) : base(controller, record) { }

        private UnitCountry(Context context) : this(ControllerCountry.CreateContext(context), RecordCountry.CreateRecord()) { }

        public UnitCountry() : this(Context.CreateContext()) { }

        #endregion
    }
}
