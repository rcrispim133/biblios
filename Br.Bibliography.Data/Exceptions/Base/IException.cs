using Br.Bibliography.Model.Base;

namespace Br.Bibliography.Data.Exceptions.Base
{
    public interface IException<TEntity> where TEntity : class 
    {
        TEntity? Entity { get; init; }
    }
}
