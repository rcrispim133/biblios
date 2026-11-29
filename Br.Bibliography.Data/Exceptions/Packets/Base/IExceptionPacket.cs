using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Packets.Base
{
    public interface IExceptionPacket<TEntity> : IException<TEntity> where TEntity : class, IEntity<TEntity>
    {
    }
}
