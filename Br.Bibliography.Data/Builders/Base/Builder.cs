using Microsoft.EntityFrameworkCore;


namespace Br.Bibliography.Data.Builders.Base
{
    public abstract class Builder : IBuilder
    {
        public abstract string[] EntityNameParts { get; }

        public abstract void Build(ModelBuilder builder);
    }
}
