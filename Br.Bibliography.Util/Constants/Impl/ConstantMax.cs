using Br.Bibliography.Util.Constants.Interfaces;

namespace Br.Bibliography.Util.Constants.Impl
{
    public class ConstantMax : IConstantMax
    {
        #region Constructor

        private ConstantMax() { }

        #endregion

        #region Factory

        public static IConstantMax CreateConstant() => new ConstantMax();

        #endregion

        #region Constants

        public int Text => 144;

        public int Desc => 500;

        public int Acronym => 8;

        public int Raw => 1024 * 1024;

        public int Name => 96;

        public int Role => 16;

        public int Username => 24;

        public int Email => 96;

        public int Password => 32;

        public int Claim => 16;

        public int Mark => 4;

        public int Provider => 32;

        #endregion
    }
}
