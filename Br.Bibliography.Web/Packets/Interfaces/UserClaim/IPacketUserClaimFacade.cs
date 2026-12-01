using Br.Bibliography.Web.Packets.Interfaces.User;

namespace Br.Bibliography.Web.Packets.Interfaces.UserClaim
{
    public interface IPacketUserClaimFacade :
        IPacketUserClaimKey,
        IPacketUserClaimId,
        IPacketUserClaim,
        IPacketUserCompose
    { }
}
