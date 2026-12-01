using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.UserRole
{
    public interface IEntityUserRoleEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityUserRole>? EnumerableUserRole { get; init; }
    }
}
