using Br.Bibliography.Data.Exceptions.Testing.Base;
using Br.Bibliography.Data.Exceptions.Testing.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Testing.Impl
{
    public class ExceptionTestingRole : ExceptionTesting<EntityRole>, IExceptionTestingRole
    {
        #region CONSTRUCTOR

        protected ExceptionTestingRole(EntityRole? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionTestingRole CreateException(EntityRole? entity, string? message) => new ExceptionTestingRole(entity, message);

        #endregion
    }
}
