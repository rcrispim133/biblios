using Br.Bibliography.Data.Exceptions.Testing.Base;
using Br.Bibliography.Data.Exceptions.Testing.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Testing.Impl
{
    public class ExceptionTestingUserLogin : ExceptionTesting<EntityUserLogin>, IExceptionTestingUserLogin
    {
        #region CONSTRUCTOR

        protected ExceptionTestingUserLogin(EntityUserLogin? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionTestingUserLogin CreateException(EntityUserLogin? entity, string? message) => new ExceptionTestingUserLogin(entity, message);

        #endregion
    }
}
