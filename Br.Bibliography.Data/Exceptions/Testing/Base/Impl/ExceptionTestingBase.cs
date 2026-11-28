using Br.Bibliography.Data.Exceptions.Testing.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Testing.Base.Impl
{
    public class ExceptionTestingBase : ExceptionTesting, IExceptionTestingBase
    {
        #region Constructor

        protected ExceptionTestingBase(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionTestingBase Throw(string? message) => new ExceptionTestingBase(message);

        #endregion
    }
}
