using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces.Identity;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl.Identity
{
    public class PacketUser : Packet<EntityUser>, IPacketUser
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
