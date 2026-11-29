using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketUserRole : Packet<EntityUserRole>, IPacketUserRole
    {
        #region CONSTRUCTOR

        private PacketUserRole(EntityUserRole? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region FACTORY

        public static IPacketUserRole CreatePacket(EntityUserRole? payload, HttpStatusCode httpStatusCode) => new PacketUserRole(payload, httpStatusCode);

        #endregion
    }
}
