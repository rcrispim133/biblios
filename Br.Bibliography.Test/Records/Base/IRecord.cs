using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Testing.Records.Base
{
    public interface IRecord<TEntity, TPacket> where TEntity : class where TPacket : IPacket<TEntity>
    {
        TEntity? EntityDefault { get; }

        TEntity? EntityBaseNull { get; }

        TEntity? EntityBaseZeroKey { get; }

        TEntity? EntityBaseMinKey { get; }

        TEntity? EntityBaseMaxKey { get; }

        TEntity? EntityBaseRandomKey { get; }

        TEntity? EntityTextNull { get; }

        TEntity? EntityTextEmpty { get; }

        TEntity? EntityTextWhitespace { get; }

        TEntity? EntityTextBlank { get; }

        TEntity? EntityTextDefault { get; }

        TEntity? EntityTextOverflow { get; }

        TEntity? EntityTextRandom { get; }

        TEntity? EnumerableDefault { get; }

        TEntity? EnumerableEmpty { get; }

        TEntity? EnumerableNull { get; }
    }
}
