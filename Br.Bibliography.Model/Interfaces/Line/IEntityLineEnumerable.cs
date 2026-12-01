using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Line
{
    public interface IEntityLineEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityLine>? EnumerableLine { get; init; }
    }
}
