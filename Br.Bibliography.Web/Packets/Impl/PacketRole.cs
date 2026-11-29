using Br.Bibliography.Data.Exceptions.Packets.Impl;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketRole : Packet<EntityRole>, IPacketRole
    {
        #region CONSTRUCTOR

        private PacketRole(EntityRole? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketRole? exception) : base(entity, httpStatusCode, message, exception)
        {
        }

        #endregion

        #region FACTORY

        private static IPacketRole CreatePacket(EntityRole? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketRole? exception) => new PacketRole(entity, httpStatusCode, message, exception);

        public static IPacketRole CreatePacket(EntityRole? entity) => CreatePacket(entity, System.Net.HttpStatusCode.OK, string.Empty, null);

        public static IPacketRole CreatePacket(string? message, ExceptionPacketRole? exception) => CreatePacket(null, System.Net.HttpStatusCode.InternalServerError, message, exception);

        public static IPacketRole CreatePacket(ExceptionPacketRole? exception) => CreatePacket(string.Empty, exception);

        #endregion
    }
}
