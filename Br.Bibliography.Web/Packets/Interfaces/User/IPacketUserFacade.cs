using Br.Bibliography.Web.Packets.Interfaces.User;
using Br.Bibliography.Web.Packets.Interfaces.UserClaim;
using Br.Bibliography.Web.Packets.Interfaces.UserLogin;

namespace Br.Bibliography.Web.Packets.Interfaces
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
