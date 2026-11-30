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
    public sealed class UnitUser : Unit<EntityUser, IPacketUser, IRecordUser, IControllerUser>, IUnitUser
    {
        #region CONSTRUCTORS

        private UnitUser(IControllerUser controller, IRecordUser record) : base(controller, record) { }

        private UnitUser(Context context) : this(ControllerUser.CreateContext(context), RecordUser.CreateRecord()) { }

        public UnitUser() : this(Context.CreateContext()) { }

        #endregion
    }
}