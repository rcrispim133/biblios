using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Title
{
    public interface IEntityTitleEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityTitle>? EnumerableTitle { get; init; }
    }
}
