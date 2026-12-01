using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.City
{
    public interface IEntityCityEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityCity>? EnumerableCity { get; init; }
    }
}
