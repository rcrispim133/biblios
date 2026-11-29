using Br.Bibliography.Testing.Records.Base;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Testing.Units.Base.Interfaces
{
    public interface IUnitBase<TEntity, TRecord, TPacket, TController> : IUnit 
        where TController : IController<TEntity, TPacket> 
        where TPacket : IPacket<TEntity> 
        where TRecord : IRecord<TEntity,TPacket>
        where TEntity : class
    {
        #region Properties

        TController Controller { get; init; }

        #endregion

        #region Success

        #region Create

        void SuccessCreateEntityBaseDefault();

        void SuccessCreateEntityBaseZeroKey();

        void SuccessCreateEntityBaseMinKey();

        void SuccessCreateEntityBaseMaxKey();

        void SuccessCreateEntityBaseRandomKey();

        #endregion

        #endregion

        #region Error

        #region Create

        void ErrorCreateEntityBaseNull();

        #endregion

        #endregion
    }
}
