using Br.Bibliography.Data.Exceptions.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Base.Impl
{
    public class ExceptionText : ExceptionBase, IExceptionText
    {
        #region Constructor

        protected ExceptionText(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionText Throw(string? message) => new ExceptionText(message);

        #endregion
    }
}
