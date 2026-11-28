using Br.Bibliography.Data.Exceptions.Repositories.Base.Impl;
using Br.Bibliography.Data.Exceptions.Repositories.Interfaces.Identity;

namespace Br.Bibliography.Data.Exceptions.Repositories.Impl.Identity
{
    public class ExceptionRepositoryUser : ExceptionRepositoryBase, IExceptionRepositoryUser
    {
        #region Constructor

        private ExceptionRepositoryUser(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRepositoryUser Throw(string? message) => new ExceptionRepositoryUser(message);

        #endregion
    }
}
