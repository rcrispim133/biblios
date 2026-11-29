using Br.Bibliography.Testing.Records.Base;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Testing.Units.Base
{
    public interface IUnit<TEntity, TPacket, TRecord, TController>
        where TEntity : class
        where TPacket : IPacket<TEntity>
        where TRecord : IRecord<TEntity, TPacket>
        where TController : IController<TEntity, TPacket>
    {
        #region PROPERTIES

        TController Controller { get; init; }

        TRecord Record { get; init; }

        #endregion

        #region BASE

        void SuccessCreateEntityBaseDefault();

        void SuccessCreateEntityBaseZeroKey();

        void SuccessCreateEntityBaseMinKey();

        void SuccessCreateEntityBaseMaxKey();

        void SuccessCreateEntityBaseRandomKey();

        #endregion

        #region TEXT

        void SuccessCreateEntityTextDefault();

        void SuccessCreateEntityTextBlank();

        void SuccessCreateEntityTextEmpty();

        void SuccessCreateEntityTextOverflow();

        void SuccessCreateEntityTextRandom();

        void ErrorCreateEntityBaseNull();

        void ErrorCreateEntityTextNull();

        #endregion
    }
}
