using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Impl;
using Br.Bibliography.Test.Records.Interfaces;
using Br.Bibliography.Test.Units.Base;
using Br.Bibliography.Test.Units.Interfaces.Country;
using Br.Bibliography.Web.Controllers.Impl;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Interfaces;

namespace Br.Bibliography.Test.Units.Impl
{
    [TestClass]
    public sealed class UnitCountry : 
        Unit<EntityCountry, IPacketCountry, IRecordCountry, IControllerCountry>, IUnitCountryFacade
    {
        #region CONSTRUCTORS

        private UnitCountry(IControllerCountry controller, IRecordCountry record) : base(controller, record) { }

        private UnitCountry(Context context) : this(ControllerCountry.CreateContext(context), RecordCountry.CreateRecord()) { }

        public UnitCountry() : this(Context.CreateContext()) { }

        #endregion

        #region SUCCESS

        public void SuccessCreateEntityBaseDefault()
        {
            throw new NotImplementedException();
        }

        public void SuccessCreateEntityBaseZeroKey()
        {
            throw new NotImplementedException();
        }

        public void SuccessCreateEntityBaseMinKey()
        {
            throw new NotImplementedException();
        }

        public void SuccessCreateEntityBaseMaxKey()
        {
            throw new NotImplementedException();
        }

        public void SuccessCreateEntityBaseRandomKey()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region TEXT

        public void SuccessCreateEntityTextDefault()
        {
            throw new NotImplementedException();
        }

        public void SuccessCreateEntityTextBlank()
        {
            throw new NotImplementedException();
        }

        public void SuccessCreateEntityTextEmpty()
        {
            throw new NotImplementedException();
        }

        public void SuccessCreateEntityTextOverflow()
        {
            throw new NotImplementedException();
        }

        public void SuccessCreateEntityTextRandom()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region ERRORS

        public void ErrorCreateEntityBaseNull()
        {
            throw new NotImplementedException();
        }

        public void ErrorCreateEntityTextNull()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
