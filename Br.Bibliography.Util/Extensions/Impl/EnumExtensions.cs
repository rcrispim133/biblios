namespace Br.Bibliography.Util.Extensions.Impl
{
    public static class EnumExtensions
    {
        public static int ParseFromEnum(this Enum value) => Convert.ToInt32(value);
    }
}
