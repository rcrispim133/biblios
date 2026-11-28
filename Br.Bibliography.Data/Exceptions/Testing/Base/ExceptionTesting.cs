using Br.Bibliography.Data.Exceptions.Repositories.Base;

namespace Br.Bibliography.Data.Exceptions.Testing.Base
{
    public class ExceptionTesting : Exceptions.Base.Exception, IExceptionRepository
    {
        #region Constructor

        protected ExceptionTesting(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionTesting Throw(string? message) => new ExceptionTesting(message);

        #endregion
    }
}
