namespace Br.Bibliography.Data.Exceptions.Base
{
    public class Exception : System.Exception, IException
    {
        #region Constructor

        protected Exception(string? message) : base(message) { }

        #endregion

        #region Throw

        public static Exception Throw(string? message) => new Exception(message);

        #endregion
    }
}
