using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketRole : Packet<EntityRole>, IPacketRole
    {
        #region CONSTRUCTOR

        private PacketRole(EntityRole? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region FACTORY

        public static IPacketRole CreatePacket(EntityRole? payload, HttpStatusCode httpStatusCode) => new PacketRole(payload, httpStatusCode);

        #endregion
    }
}
