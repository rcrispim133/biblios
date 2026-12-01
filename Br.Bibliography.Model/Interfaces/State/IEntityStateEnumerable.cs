using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.State
{
    public interface IEntityStateEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityState>? EnumerableState { get; init; }
    }
}
