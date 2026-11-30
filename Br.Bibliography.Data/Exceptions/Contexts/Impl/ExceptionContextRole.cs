using Br.Bibliography.Data.Exceptions.Contexts.Base;
using Br.Bibliography.Data.Exceptions.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Contexts.Impl
{
    public class ExceptionContextRole : ExceptionContext<EntityRole>, IExceptionContextRole
    {
        #region CONSTRUCTOR

        private ExceptionContextRole(EntityRole? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionContextRole CreateException(EntityRole? entity, string? message) => new ExceptionContextRole(entity, message); // TODO: MESSAGE

        #endregion
    }
}
