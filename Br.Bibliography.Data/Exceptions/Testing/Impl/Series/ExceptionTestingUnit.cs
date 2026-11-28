using Br.Bibliography.Data.Exceptions.Testing.Base.Impl;
using Br.Bibliography.Data.Exceptions.Testing.Interfaces.Series;

namespace Br.Bibliography.Data.Exceptions.Testing.Impl.Series
{
    public class ExceptionTestingUnit : ExceptionTestingAcronym, IExceptionTestingUnit
    {
        #region Constructor

        protected ExceptionTestingUnit(string? message) : base(message)
        {
        }

        #endregion

        #region Throw

        public new static ExceptionTestingUnit Throw(string? message) => new ExceptionTestingUnit(message);

        #endregion
    }
}
