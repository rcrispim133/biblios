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
    public sealed class UnitRole : Unit<EntityRole, IPacketRole, IRecordRole, IControllerRole>, IUnitRole
    {
        #region CONSTRUCTORS

        private UnitRole(IControllerRole controller, IRecordRole record) : base(controller, record) { }

        private UnitRole(Context context) : this(ControllerRole.CreateContext(context), RecordRole.CreateRecord()) { }

        public UnitRole() : this(Context.CreateContext()) { }

        #endregion
    }
}
