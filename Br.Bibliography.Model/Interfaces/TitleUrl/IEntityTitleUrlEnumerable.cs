using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.TitleUrl
{
    public interface IEntityTitleUrlEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityTitleUrl>? EnumerableTitleUrl { get; init; }
    }
}
