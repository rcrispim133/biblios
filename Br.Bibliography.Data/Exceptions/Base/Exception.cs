using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Exceptions.Base
{
    public abstract class Exception<TEntity> : System.Exception, IException<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region CONSTRUCTOR

        protected Exception(TEntity? entity) : base(string.Empty) 
        {
            Entity = entity;
        }

        #endregion

        #region PROPERTIES

        public virtual TEntity? Entity { get; init; }

        #endregion
    }
}
