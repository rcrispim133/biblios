using Br.Bibliography.Data.Exceptions.Repositories.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base.Impl
{
    internal class ExceptionRepositoryRaw : ExceptionRepositoryText, IExceptionRepositoryRaw
    {
        #region Constructor

        protected ExceptionRepositoryRaw(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRepositoryRaw Throw(string? message) => new ExceptionRepositoryRaw(message);

        #endregion
    }
}
