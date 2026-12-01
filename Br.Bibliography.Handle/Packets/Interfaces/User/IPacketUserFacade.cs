using Br.Bibliography.Handle.Packets.Interfaces.UserClaim;
using Br.Bibliography.Handle.Packets.Interfaces.UserLogin;

namespace Br.Bibliography.Handle.Packets.Interfaces.User
{
    public interface IPacketUserFacade :
        IPacketUserKey,
        IPacketUserId,
        IPacketUser,
        IPacketUserClaimEnumerable,
        IPacketUserRoleEnumerable,
        IPacketUserLoginEnumerable
    { }
}
