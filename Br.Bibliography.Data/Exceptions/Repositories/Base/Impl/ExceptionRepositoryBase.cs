using Br.Bibliography.Data.Exceptions.Repositories.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base.Impl
{
    public abstract class ExceptionRepositoryBase : Exceptions.Base.Exception, IExceptionRepositoryBase
    {
        #region Constructor

        protected ExceptionRepositoryBase(string? message) : base(message)
        {
        }

        #endregion
    }
}
