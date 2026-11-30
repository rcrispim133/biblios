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
    public sealed class UnitUserClaim : Unit<EntityUserClaim, IPacketUserClaim, IRecordUserClaim, IControllerUserClaim>, IUnitUserClaim
    {
        #region CONSTRUCTORS

        private UnitUserClaim(IControllerUserClaim controller, IRecordUserClaim record) : base(controller, record) { }

        private UnitUserClaim(Context context) : this(ControllerUserClaim.CreateContext(context), RecordUserClaim.CreateRecord()) { }

        public UnitUserClaim() : this(Context.CreateContext()) { }

        #endregion
    }
}