using Br.Bibliography.Handle.Packets.Interfaces.User;

namespace Br.Bibliography.Handle.Packets.Interfaces.UserLogin
{
    public interface IPacketUserLoginFacade :
        IPacketUserLoginKey,
        IPacketUserCompose,
        IPacketUserLogin
    { }
}
