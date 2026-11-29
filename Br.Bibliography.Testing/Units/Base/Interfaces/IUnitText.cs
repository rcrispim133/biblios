using Br.Bibliography.Testing.Records.Base;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Testing.Units.Base.Interfaces
{
    public interface IUnitText<TEntity, TRecord, TPacket, TController> : 
        IUnitBase<TEntity, TRecord, TPacket, TController>
            where TController : IController<TEntity, TPacket>
            where TPacket : IPacket<TEntity>
            where TRecord : IRecord<TEntity, TPacket>
            where TEntity : class
    {

        #region Success

        #region Create

        void SuccessCreateEntityTextDefault();

        void SuccessCreateEntityTextBlank();

        void SuccessCreateEntityTextEmpty();

        void SuccessCreateEntityTextOverflow();

        void SuccessCreateEntityTextRandom();

        #endregion

        #endregion

        #region Error

        #region Create

        void ErrorCreateEntityTextNull();

        #endregion

        #endregion
    }
}
