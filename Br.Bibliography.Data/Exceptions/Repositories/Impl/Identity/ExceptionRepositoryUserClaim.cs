using Br.Bibliography.Data.Exceptions.Repositories.Base.Impl;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces.Identity;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl.Identity
{
    public class ExceptionRepositoryUserClaim : ExceptionRepositoryBase, IExceptionRepositoryUserClaim
    {
        #region Constructor

        protected ExceptionRepositoryUserClaim(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRepositoryUserClaim Throw(string? message) => new ExceptionRepositoryUserClaim(message);

        #endregion
    }
}
