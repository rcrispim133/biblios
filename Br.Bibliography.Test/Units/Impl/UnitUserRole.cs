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
    public sealed class UnitUserRole : Unit<EntityUserRole, IPacketUserRole, IRecordUserRole, IControllerUserRole>, IUnitUserRole
    {
        #region CONSTRUCTORS

        private UnitUserRole(IControllerUserRole controller, IRecordUserRole record) : base(controller, record) { }

        private UnitUserRole(Context context) : this(ControllerUserRole.CreateContext(context), RecordUserRole.CreateRecord()) { }

        public UnitUserRole() : this(Context.CreateContext()) { }

        #endregion
    }
}