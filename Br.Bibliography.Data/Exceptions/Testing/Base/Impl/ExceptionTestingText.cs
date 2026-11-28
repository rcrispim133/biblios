using Br.Bibliography.Data.Exceptions.Testing.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Testing.Base.Impl
{
    public class ExceptionTestingText : ExceptionTestingBase, IExceptionTestingText
    {
        #region Constructor

        protected ExceptionTestingText(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionTestingBase Throw(string? message) => new ExceptionTestingText(message);

        #endregion
    }
}
