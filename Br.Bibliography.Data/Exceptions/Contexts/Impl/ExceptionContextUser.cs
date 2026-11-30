using Br.Bibliography.Data.Exceptions.Contexts.Base;
using Br.Bibliography.Data.Exceptions.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Contexts.Impl
{
    public class ExceptionContextUser : ExceptionContext<EntityUser>, IExceptionContextUser
    {
        #region CONSTRUCTOR

        private ExceptionContextUser(EntityUser? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionContextUser CreateException(EntityUser? entity, string? message) => new ExceptionContextUser(entity, message); // TODO: MESSAGE

        #endregion
    }
}
