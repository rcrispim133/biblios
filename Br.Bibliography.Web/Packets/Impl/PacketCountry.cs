using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketCountry : Packet<EntityCountry>, IPacketCountry
    {
        #region CONSTRUCTOR

        private PacketCountry(EntityCountry? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region FACTORY

        public static IPacketCountry CreatePacket(EntityCountry? payload, HttpStatusCode httpStatusCode) => new PacketCountry(payload, httpStatusCode);

        #endregion
    }
}
