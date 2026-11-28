namespace Br.Bibliography.Data.Exceptions.Base.Interfaces
{
    public interface IExceptionText<TEntity> : IExceptionBase<TEntity> where TEntity : class, IExceptionBase<TEntity>, new()
    {
    }
}
