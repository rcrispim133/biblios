using Br.Bibliography.Data.Exceptions.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Base.Impl
{
    public class ExceptionBase : Exception, IExceptionBase
    {
        #region Constructor

        protected ExceptionBase(string? message) : base(message) { }

        #endregion

        #region Throw

        public new static ExceptionBase Throw(string? message) => new ExceptionBase(message);

        #endregion
    }
}
