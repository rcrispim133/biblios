using Br.Bibliography.Data.Exceptions.Repositories.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base.Impl
{
    public class ExceptionRepositoryText : ExceptionRepositoryBase, IExceptionRepositoryText
    {
        #region Constructor

        protected ExceptionRepositoryText(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRepositoryText Throw(string? message) => new ExceptionRepositoryText(message);

        #endregion
    }
}
