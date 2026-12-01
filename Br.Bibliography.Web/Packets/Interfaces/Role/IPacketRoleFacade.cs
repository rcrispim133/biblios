using Br.Bibliography.Web.Packets.Interfaces.User;

namespace Br.Bibliography.Web.Packets.Interfaces.Role
{
    public interface IPacketRoleFacade :
        IPacketRoleKey,
        IPacketRoleId,
        IPacketRoleName,
        IPacketUserRoleEnumerable
    { }
}
