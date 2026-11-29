using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketUserClaim : Packet<EntityUserClaim>, IPacketUserClaim
    {
        #region CONSTRUCTOR

        private PacketUserClaim(EntityUserClaim? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region FACTORY

        public static IPacketUserClaim CreatePacket(EntityUserClaim? payload, HttpStatusCode httpStatusCode) => new PacketUserClaim(payload, httpStatusCode);

        #endregion
    }
}
