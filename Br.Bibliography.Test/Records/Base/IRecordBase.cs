using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Test.Records.Base
{
    public interface IRecordBase<TEntity, TPacket> :
        IRecord<TEntity, TPacket>
        where TEntity : class, IEntity<TEntity> where TPacket : IPacket<TEntity>
    {
        #region BASE

        TEntity? EntityDefault { get; }

        TEntity? EntityBaseNull { get; }

        TEntity? EntityBaseZeroKey { get; }

        TEntity? EntityBaseMinKey { get; }

        TEntity? EntityBaseMaxKey { get; }

        TEntity? EntityBaseRandomKey { get; }

        #endregion
    }
}
