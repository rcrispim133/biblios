using Br.Bibliography.Data.Exceptions.Base;

namespace Br.Bibliography.Data.Exceptions.Testing.Base
{
    public interface IExceptionTesting<TEntity> : IException<TEntity> where TEntity : class
    {
    }
}
