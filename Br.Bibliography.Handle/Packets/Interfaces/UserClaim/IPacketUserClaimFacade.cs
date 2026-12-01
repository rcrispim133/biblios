using Br.Bibliography.Handle.Packets.Interfaces.User;

namespace Br.Bibliography.Handle.Packets.Interfaces.UserClaim
{
    public interface IPacketUserClaimFacade :
        IPacketUserClaimKey,
        IPacketUserClaimId,
        IPacketUserClaim,
        IPacketUserCompose
    { }
}
