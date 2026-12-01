using Br.Bibliography.Model.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Test.Records.Base
{
    public interface IRecordBase<TEntity, TPacket> :
        IRecord<TEntity, TPacket>
        where TEntity : class 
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
