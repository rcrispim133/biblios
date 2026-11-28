using Br.Bibliography.Model.Entities.Impl.Identity;
using Br.Bibliography.Web.Packets.Base.Impl;
using Br.Bibliography.Web.Packets.Interfaces.Identity;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl.Identity
{
    public class PacketUser : PacketBase<EntityUser, IPacketUser>, IPacketUser
    {
        #region Constructor

        private PacketUser(EntityUser? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region Factory

        public static IPacketUser Factory(EntityUser? payload, HttpStatusCode httpStatusCode) => new PacketUser(payload, httpStatusCode);

        #endregion
    }
}
