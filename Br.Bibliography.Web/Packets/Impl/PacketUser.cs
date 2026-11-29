using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketUser : Packet<EntityUser>, IPacketUser
    {
        #region CONSTRUCTOR

        private PacketUser(EntityUser? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region FACTORY

        public static IPacketUser CreatePacket(EntityUser? payload, HttpStatusCode httpStatusCode) => new PacketUser(payload, httpStatusCode);

        #endregion
    }
}
