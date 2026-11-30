using Br.Bibliography.Data.Exceptions.Contexts.Base;
using Br.Bibliography.Data.Exceptions.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Contexts.Impl
{
    public class ExceptionContextUserRole : ExceptionContext<EntityUserRole>, IExceptionContextUserRole
    {
        #region CONSTRUCTOR

        private ExceptionContextUserRole(EntityUserRole? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionContextUserRole CreateException(EntityUserRole? entity, string? message) => new ExceptionContextUserRole(entity, message); // TODO: MESSAGE

        #endregion
    }
}
