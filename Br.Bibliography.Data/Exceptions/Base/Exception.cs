namespace Br.Bibliography.Data.Exceptions.Base
{
    public abstract class Exception : System.Exception, IException
    {
        #region Constructor

        protected Exception(string? message) => Message = message ?? string.Empty;

        #endregion

        #region Properties

        public new virtual string? Message { get; init; }

        #endregion
    }
}
