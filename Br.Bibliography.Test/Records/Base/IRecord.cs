using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Test.Records.Base
{
    public interface IRecord<TEntity, TPacket> where TEntity : class, IEntity<TEntity> where TPacket : IPacket<TEntity>
    {
        #region BASE

        TEntity? EntityDefault { get; }

        TEntity? EntityBaseNull { get; }

        TEntity? EntityBaseZeroKey { get; }

        TEntity? EntityBaseMinKey { get; }

        TEntity? EntityBaseMaxKey { get; }

        TEntity? EntityBaseRandomKey { get; }

        #endregion

        #region TEXT

        TEntity? EntityTextNull { get; }

        TEntity? EntityTextEmpty { get; }

        TEntity? EntityTextWhitespace { get; }

        TEntity? EntityTextBlank { get; }

        TEntity? EntityTextDefault { get; }

        TEntity? EntityTextOverflow { get; }

        TEntity? EntityTextRandom { get; }

        #endregion

        #region ENUMERABLE

        TEntity? EnumerableDefault { get; }

        TEntity? EnumerableEmpty { get; }

        TEntity? EnumerableNull { get; }

        #endregion
    }
}
