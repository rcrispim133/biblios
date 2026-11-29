using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Packets.Base
{
    public class ExceptionPacket<TEntity> : Exception<TEntity>, IExceptionRepository<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region CONSTRUCTOR

        protected ExceptionPacket(TEntity? entity, string? message) : base(entity, message)
        {
        }

        #endregion
    }
}
