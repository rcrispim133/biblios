using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.UserLogin
{
    public interface IEntityUserLoginEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityUserLogin>? EnumerableUserLogin { get; init; }
    }
}
