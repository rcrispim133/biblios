namespace Br.Bibliography.Util.Extensions.Impl
{
    public static class ExtensionFactory 
    {
        public static TBuilder Singleton<TBuilder>(this TBuilder builder) where TBuilder : new()  => builder ?? new TBuilder();
    }
}
