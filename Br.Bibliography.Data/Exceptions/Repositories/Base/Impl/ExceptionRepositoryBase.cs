using Br.Bibliography.Data.Exceptions.Repositories.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base.Impl
{
    public class ExceptionRepositoryBase : Exceptions.Base.Exception, IExceptionRepositoryBase
    {
        #region Constructor

        protected ExceptionRepositoryBase(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRepositoryBase Throw(string? message) => new ExceptionRepositoryBase(message);

        #endregion
    }
}
