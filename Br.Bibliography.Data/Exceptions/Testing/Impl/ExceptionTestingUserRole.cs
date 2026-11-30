using Br.Bibliography.Data.Exceptions.Testing.Base;
using Br.Bibliography.Data.Exceptions.Testing.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Testing.Impl
{
    public class ExceptionTestingUserRole : ExceptionTesting<EntityUserRole>, IExceptionTestingUserRole
    {
        #region CONSTRUCTOR

        protected ExceptionTestingUserRole(EntityUserRole? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionTestingUserRole CreateException(EntityUserRole? entity, string? message) => new ExceptionTestingUserRole(entity, message);

        #endregion
    }
}
