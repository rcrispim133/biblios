using Br.Bibliography.Model.Entities.Impl.Identity;
using Br.Bibliography.Web.Packets.Base.Impl;
using Br.Bibliography.Web.Packets.Interfaces.Identity;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl.Identity
{
    public class PacketRole : PacketBase<EntityRole, IPacketRole>, IPacketRole
    {
        #region Constructor

        private PacketRole(EntityRole? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region Factory

        public static IPacketRole Factory(EntityRole? payload, HttpStatusCode httpStatusCode) => new PacketRole(payload, httpStatusCode);

        #endregion
    }
}
