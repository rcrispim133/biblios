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
        TController Controller { get; init; }

        TRecord Record { get; init; }

        void SuccessCreateEntityBaseDefault();

        void SuccessCreateEntityBaseZeroKey();

        void SuccessCreateEntityBaseMinKey();

        void SuccessCreateEntityBaseMaxKey();

        void SuccessCreateEntityBaseRandomKey();

        void SuccessCreateEntityTextDefault();

        void SuccessCreateEntityTextBlank();

        void SuccessCreateEntityTextEmpty();

        void SuccessCreateEntityTextOverflow();

        void SuccessCreateEntityTextRandom();

        void ErrorCreateEntityBaseNull();

        void ErrorCreateEntityTextNull();
    }
}
