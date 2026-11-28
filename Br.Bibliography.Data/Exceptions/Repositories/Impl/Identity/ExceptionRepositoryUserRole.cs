using Br.Bibliography.Data.Exceptions.Repositories.Base.Impl;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces.Identity;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl.Identity
{
    public class ExceptionRepositoryUserRole : ExceptionRepositoryBase, IExceptionRepositoryUserRole
    {
        #region Constructor

        private ExceptionRepositoryUserRole(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRepositoryUserRole Throw(string? message) => new ExceptionRepositoryUserRole(message);

        #endregion
    }
}
