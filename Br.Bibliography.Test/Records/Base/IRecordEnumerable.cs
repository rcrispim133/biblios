using Br.Bibliography.Model.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Test.Records.Base
{
    public interface IRecordEnumerable<TEntity, TPacket> :
        IRecord<TEntity, TPacket> 
        where TEntity : class 
    {
        #region ENUMERABLE

        TEntity? EnumerableDefault { get; }

        TEntity? EnumerableEmpty { get; }

        TEntity? EnumerableNull { get; }

        #endregion
    }
}
