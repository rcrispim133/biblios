using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Web.Packets.Base
{
    public interface IPacket<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region PROPERTIES

        int HttpStatusCode { get; init; }

        TEntity? Entity { get; init; }

        string? Message { get; init; }

        IException<TEntity>? Exception { get; init; }

        #endregion
    }
}
