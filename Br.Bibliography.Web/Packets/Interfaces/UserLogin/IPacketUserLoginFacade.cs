using Br.Bibliography.Web.Packets.Interfaces.User;

namespace Br.Bibliography.Web.Packets.Interfaces.UserLogin
{
    public interface IPacketUserLoginFacade :
        IPacketUserLoginKey,
        IPacketUserCompose,
        IPacketUserLogin
    { }
}
