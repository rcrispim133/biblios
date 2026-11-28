using Br.Bibliography.Data.Exceptions.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Base.Impl
{
    public class ExceptionRaw : ExceptionText, IExceptionRaw
    {
        #region Constructor

        protected ExceptionRaw(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionRaw Throw(string? message) => new ExceptionRaw(message);

        #endregion
    }
}
