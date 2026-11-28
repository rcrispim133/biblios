using Microsoft.EntityFrameworkCore;


namespace Br.Bibliography.Data.Builders.Base
{
    public interface IBuilder
    {
        string[] EntityNameParts { get; }

        void Build(ModelBuilder builder);
    }
}
