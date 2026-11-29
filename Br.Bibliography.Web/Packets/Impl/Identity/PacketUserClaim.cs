using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces.Identity;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl.Identity
{
    public class PacketUserClaim : Packet<EntityUserClaim>, IPacketUserClaim
    {
        #region Constructor

        private PacketUserClaim(EntityUserClaim? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region Factory

        public static IPacketUserClaim Factory(EntityUserClaim? payload, HttpStatusCode httpStatusCode) => new PacketUserClaim(payload, httpStatusCode);

        #endregion
    }
}
