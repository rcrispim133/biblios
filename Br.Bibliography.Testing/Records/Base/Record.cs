using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Testing.Records.Base
{
    public abstract class Record<TEntity, TPacket> : IRecord<TEntity, TPacket> where TEntity : class where TPacket : IPacket<TEntity>
    {
        #region BASE

        public abstract TEntity? EntityBaseDefault { get; init; }

        public abstract TEntity? EntityBaseNull { get; init; }

        public abstract TEntity? EntityBaseZeroKey { get; init; }

        public abstract TEntity? EntityBaseMinKey { get; init; }

        public abstract TEntity? EntityBaseMaxKey { get; init; }

        public abstract TEntity? EntityBaseRandomKey { get; init; }

        #endregion

        #region TEXT

        public abstract TEntity? EntityTextNull { get; init; }

        public abstract TEntity? EntityTextEmpty { get; init; }

        public abstract TEntity? EntityTextWhitespace { get; init; }

        public abstract TEntity? EntityTextRandom { get; init; }

        #endregion
    }
}
