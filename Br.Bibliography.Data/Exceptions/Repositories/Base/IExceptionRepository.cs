using Br.Bibliography.Data.Exceptions.Base;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base
{
    public interface IExceptionRepository<TEntity> : IException<TEntity> where TEntity : class
    {
    }
}
