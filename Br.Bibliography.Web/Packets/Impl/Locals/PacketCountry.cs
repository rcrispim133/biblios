using Br.Bibliography.Model.Entities.Impl.Locals;
using Br.Bibliography.Web.Packets.Base.Impl;
using Br.Bibliography.Web.Packets.Interfaces.Locals;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl.Locals
{
    public class PacketCountry : PacketText<EntityCountry, IPacketCountry>, IPacketCountry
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
