using Br.Bibliography.Util.Constants.Interfaces;

namespace Br.Bibliography.Util.Constants.Impl
{
    public class ConstantMath : IConstantMath
    {
        private ConstantMath() { }

        public static IConstantMath CreateConstant() => new ConstantMath();

        public int Zero => 0;

        public int Minimum => int.MinValue;

        public int Maximum => int.MaxValue;

        public int Random => new Random(Seed).Next();

        public int Seed => 0;
    }
}
