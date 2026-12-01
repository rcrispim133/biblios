using Br.Bibliography.Handle.Packets.Interfaces.Role;
using Br.Bibliography.Handle.Packets.Interfaces.User;

namespace Br.Bibliography.Handle.Packets.Interfaces.UserRole
{
    public interface IPacketUserRoleFacade :
        IPacketUserRoleKey,
        IPacketUserCompose,
        IPacketRoleCompose
    { }
}
