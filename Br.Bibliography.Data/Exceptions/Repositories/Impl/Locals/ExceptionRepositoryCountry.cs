using Br.Bibliography.Data.Exceptions.Repositories.Base.Impl;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces.Locals;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl.Locals
{
    public class ExceptionRepositoryCountry : ExceptionRepositoryText, IExceptionRepositoryCountry
    {
        #region Constructor

        private ExceptionRepositoryCountry(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRepositoryCountry Throw(string? message) => new ExceptionRepositoryCountry(message);

        #endregion
    }
}
