using Br.Bibliography.Util.Constants.Impl;
using Br.Bibliography.Util.Constants.Interfaces;

namespace Br.Bibliography.Util.Constants.Base
{
    public class Constant : IConstant
    {
        #region Math

        public static IConstantMath Math { get; } = ConstantMath.CreateConstant();

        #endregion

        #region Default

        public static IConstantDefault Default => ConstantDefault.CreateConstant();

        #endregion

        #region Max

        public static IConstantMax Max => ConstantMax.CreateConstant();

        #endregion

        #region Entity

        public static IConstantEntity Entity => ConstantEntity.CreateConstant();

        #endregion

        #region Properties

        public static IConstantProperties Properties => ConstantProperties.CreateConstant();

        #endregion

        #region String

        public static IConstantString String => ConstantString.CreateConstant();

        #endregion

        #region Prefix

        public static IConstantPrefix Prefix => ConstantPrefix.CreateConstant();

        #endregion

        #region Char

        public static IConstantChar Char => ConstantChar.CreateConstant();

        #endregion

        #region Repository

        public static IConstantRepository Repository => ConstantRepository.CreateConstant();

        #endregion

        #region Testing

        public static IConstantTesting Testing => ConstantTesting.CreateConstant();

        #endregion
    }
}
