using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.BiblioAuthor
{
    public interface IEntityBiblioAuthorEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityBiblioAuthor>? EnumerableBiblioAuthor { get; init; }
    }
}
