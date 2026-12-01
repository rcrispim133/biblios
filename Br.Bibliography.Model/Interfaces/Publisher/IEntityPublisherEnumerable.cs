using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Publisher
{
    public interface IEntityPublisherEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityPublisher>? EnumerablePublisher { get; init; }
    }
}
