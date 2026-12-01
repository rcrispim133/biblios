using Br.Bibliography.Web.Packets.Interfaces.Role;
using Br.Bibliography.Web.Packets.Interfaces.User;

namespace Br.Bibliography.Web.Packets.Interfaces.UserRole
{
    public interface IPacketUserRoleFacade :
        IPacketUserRoleKey,
        IPacketUserCompose,
        IPacketRoleCompose
    { }
}
