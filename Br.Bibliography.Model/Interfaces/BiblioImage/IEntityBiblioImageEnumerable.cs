using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.BiblioImage
{
    public interface IEntityBiblioImageEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityBiblioImage>? EnumerableBiblioImage { get; init; }
    }
}
