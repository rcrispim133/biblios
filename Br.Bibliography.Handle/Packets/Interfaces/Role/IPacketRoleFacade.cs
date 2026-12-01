using Br.Bibliography.Handle.Packets.Interfaces.User;

namespace Br.Bibliography.Handle.Packets.Interfaces.Role
{
    public interface IPacketRoleFacade :
        IPacketRoleKey,
        IPacketRoleId,
        IPacketRoleName,
        IPacketUserRoleEnumerable
    { }
}
