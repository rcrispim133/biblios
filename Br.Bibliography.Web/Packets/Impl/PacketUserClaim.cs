using Br.Bibliography.Data.Exceptions.Packets.Impl;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketUserClaim : Packet<EntityUserClaim>, IPacketUserClaim
    {
        #region CONSTRUCTOR

        private PacketUserClaim(EntityUserClaim? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketUserClaim? exception) : base(entity, httpStatusCode, message, exception)
        {
        }

        #endregion

        #region FACTORY

        private static IPacketUserClaim CreatePacket(EntityUserClaim? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketUserClaim? exception) => new PacketUserClaim(entity, httpStatusCode, message, exception);

        public static IPacketUserClaim CreatePacket(EntityUserClaim? entity) => CreatePacket(entity, System.Net.HttpStatusCode.OK, string.Empty, null);

        public static IPacketUserClaim CreatePacket(string? message, ExceptionPacketUserClaim? exception) => CreatePacket(null, System.Net.HttpStatusCode.InternalServerError, message, exception);

        public static IPacketUserClaim CreatePacket(ExceptionPacketUserClaim? exception) => CreatePacket(string.Empty, exception);

        #endregion
    }
}
