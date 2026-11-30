using Br.Bibliography.Util.Constants.Interfaces;

namespace Br.Bibliography.Util.Constants.Impl
{
    public class ConstantProperties : IConstantProperties
    {
        #region Constructor

        private ConstantProperties() { }

        #endregion

        #region Factory

        public static IConstantProperties CreateConstant() => new ConstantProperties();

        #endregion

        #region Constants

        public string ACTIVATION => "activation";

        public string CONFIRMED => "confirmed";

        public string DEACTIVATION => "deactivation";

        public string EMAIL => "email";

        public string MARK => "mark";

        public string NAME => "name";

        public string ORDER => "order";

        public string PASSWORD => "password";

        public string TRANSLATE => "translate";

        public string USERNAME => "username";

        public string VALUE => "value";

        public string PROVIDER => "provider";

        public string DISPLAY => "display";

        #endregion
    }
}
