using Br.Bibliography.Model.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Test.Records.Base
{
    public interface IRecord<TEntity, TPacket> where TEntity : class, IEntity<TEntity> where TPacket : IPacket<TEntity>
    {
    }
}
