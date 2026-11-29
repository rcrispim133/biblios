using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Testing.Records.Base
{
    public interface IRecord<TEntity, TPacket> where TEntity : class where TPacket : IPacket<TEntity>
    {
        #region BASE

        TEntity? EntityBaseDefault { get; init; }

        TEntity? EntityBaseNull { get; init; }

        TEntity? EntityBaseZeroKey { get; init; }

        TEntity? EntityBaseMinKey { get; init; }

        TEntity? EntityBaseMaxKey { get; init; }

        TEntity? EntityBaseRandomKey { get; init; }

        #endregion

        #region TEXT

        TEntity? EntityTextNull { get; init; }

        TEntity? EntityTextEmpty { get; init; }

        TEntity? EntityTextWhitespace { get; init; }

        TEntity? EntityTextRandom { get; init; }

        #endregion
    }
}
