using Br.Bibliography.Data.Exceptions.Testing.Base;
using Br.Bibliography.Data.Exceptions.Testing.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Testing.Impl
{
    public class ExceptionTestingUser : ExceptionTesting<EntityUser>, IExceptionTestingUser
    {
        #region CONSTRUCTOR

        protected ExceptionTestingUser(EntityUser? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionTestingUser CreateException(EntityUser? entity, string? message) => new ExceptionTestingUser(entity, message);

        #endregion
    }
}
