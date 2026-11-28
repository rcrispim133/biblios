using Br.Bibliography.Data.Exceptions.Testing.Impl.Series;
using Br.Bibliography.Model.Entities.Base.Impl;
using Br.Bibliography.Testing.Records.Base.Interfaces;
using Br.Bibliography.Testing.Units.Base.Interfaces;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Web.Controllers.Base.Interfaces;
using Br.Bibliography.Web.Packets.Base.Interfaces;

namespace Br.Bibliography.Testing.Units.Base.Impl
{
    public abstract class UnitText<TEntity, TRecord, TPacket, TController> :
        UnitBase<TEntity, TRecord, TPacket, TController>,
        IUnitText<TEntity, TRecord, TPacket, TController>
        where TController : IControllerText<TEntity, TPacket>
            where TPacket : IPacketText<TEntity>
            where TRecord : IRecordText<TEntity>
            where TEntity : EntityText<TEntity>, new()
    {
        protected UnitText(TController controller, TRecord record) : base(controller, record)
        {
        }

        public void ErrorCreateEntityTextNull()
        {
            throw ExceptionTestingUnit.Throw(Constant.Testing.NOT_IMPLEMENTED);
        }

        public void SuccessCreateEntityTextBlank()
        {
            throw ExceptionTestingUnit.Throw(Constant.Testing.NOT_IMPLEMENTED);
        }

        public void SuccessCreateEntityTextDefault()
        {
            throw ExceptionTestingUnit.Throw(Constant.Testing.NOT_IMPLEMENTED);
        }

        public void SuccessCreateEntityTextEmpty()
        {
            throw ExceptionTestingUnit.Throw(Constant.Testing.NOT_IMPLEMENTED);
        }

        public void SuccessCreateEntityTextOverflow()
        {
            throw ExceptionTestingUnit.Throw(Constant.Testing.NOT_IMPLEMENTED);
        }

        public void SuccessCreateEntityTextRandom()
        {
            throw ExceptionTestingUnit.Throw(Constant.Testing.NOT_IMPLEMENTED);
        }
    }
}
