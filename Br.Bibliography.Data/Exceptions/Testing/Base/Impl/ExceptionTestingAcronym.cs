using Br.Bibliography.Data.Exceptions.Testing.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Testing.Base.Impl
{
    public class ExceptionTestingAcronym : ExceptionTestingText, IExceptionTestingAcronym
    {
        #region Constructor

        protected ExceptionTestingAcronym(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionTestingAcronym Throw(string? message) => new ExceptionTestingAcronym(message);

        #endregion
    }
}
