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
    public sealed class UnitUserLogin : Unit<EntityUserLogin, IPacketUserLogin, IRecordUserLogin, IControllerUserLogin>, IUnitUserLogin
    {
        #region CONSTRUCTORS

        private UnitUserLogin(IControllerUserLogin controller, IRecordUserLogin record) : base(controller, record) { }

        private UnitUserLogin(Context context) : this(ControllerUserLogin.CreateContext(context), RecordUserLogin.CreateRecord()) { }

        public UnitUserLogin() : this(Context.CreateContext()) { }

        #endregion
    }
}