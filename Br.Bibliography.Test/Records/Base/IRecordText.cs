using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Test.Records.Base
{
    public interface IRecordText<TEntity, TPacket> :
        IRecord<TEntity, TPacket>
        where TEntity : class, IEntity<TEntity> where TPacket : IPacket<TEntity>
    {
        #region TEXT

        TEntity? EntityTextNull { get; }

        TEntity? EntityTextEmpty { get; }

        TEntity? EntityTextWhitespace { get; }

        TEntity? EntityTextBlank { get; }

        TEntity? EntityTextDefault { get; }

        TEntity? EntityTextOverflow { get; }

        TEntity? EntityTextRandom { get; }

        #endregion
    }
}
