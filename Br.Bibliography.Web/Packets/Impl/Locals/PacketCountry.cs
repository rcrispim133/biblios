using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces.Locals;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl.Locals
{
    public class PacketCountry : Packet<EntityCountry>, IPacketCountry
    {
        #region Constructor

        private PacketCountry(EntityCountry? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region Factory

        public static IPacketCountry Factory(EntityCountry? payload, HttpStatusCode httpStatusCode) => new PacketCountry(payload, httpStatusCode);

        #endregion
    }
}
