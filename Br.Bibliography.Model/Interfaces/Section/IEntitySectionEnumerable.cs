using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Section
{
    public interface IEntitySectionEnumerable : IEntityEnumerable
    {
        IEnumerable<EntitySection>? EnumerableSection { get; init; }
    }
}
