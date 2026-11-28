using Br.Bibliography.Data.Exceptions.Repositories.Base.Impl;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces.Identity;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl.Identity
{
    public class ExceptionRepositoryRole : ExceptionRepositoryBase, IExceptionRepositoryRole
    {
        #region Constructor

        private ExceptionRepositoryRole(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRepositoryRole Throw(string? message) => new ExceptionRepositoryRole(message);

        #endregion
    }
}
