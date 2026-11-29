using Br.Bibliography.Util.Constants.Interfaces;

namespace Br.Bibliography.Util.Constants.Impl
{
    public class ConstantTesting : IConstantTesting
    {
        #region Constructor

        private ConstantTesting() { }

        #endregion

        #region Factory

        public static IConstantTesting CreateConstant() => new ConstantTesting();

        #endregion

        #region Constants

        public string SUCCESS_NULL_ARGUMENT => Resources.ResourceTesting.SUCCESS_NULL_ARGUMENT;

        public string NOT_IMPLEMENTED => Resources.ResourceTesting.NOT_IMPLEMENTED;

        #endregion
    }
}
