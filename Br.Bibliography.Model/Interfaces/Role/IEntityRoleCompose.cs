using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Role
{
    public interface IEntityRoleCompose : IEntityCompose
    {
        int RoleId { get; set; }

        EntityRole? EntityRole { get; set; }
    }
}
