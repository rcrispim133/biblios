using Br.Bibliography.Model.Entities.Impl.Identity;
using Br.Bibliography.Web.Packets.Base.Impl;
using Br.Bibliography.Web.Packets.Interfaces.Identity;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl.Identity
{
    public class PacketUserRole : PacketBase<EntityUserRole, IPacketUserRole>, IPacketUserRole
    {
        #region Constructor

        private PacketUserRole(EntityUserRole? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion

        #region Factory

        public static IPacketUserRole Factory(EntityUserRole? payload, HttpStatusCode httpStatusCode) => new PacketUserRole(payload, httpStatusCode);

        #endregion
    }
}
