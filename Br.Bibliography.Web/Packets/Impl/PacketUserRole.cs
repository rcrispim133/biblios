using Br.Bibliography.Data.Exceptions.Packets.Impl;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketUserRole : Packet<EntityUserRole>, IPacketUserRole
    {
        #region CONSTRUCTOR

        private PacketUserRole(EntityUserRole? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketUserRole exception) : base(entity, httpStatusCode, message, exception)
        {
        }

        #endregion

        #region FACTORY

        private static IPacketUserRole CreatePacket(EntityUserRole? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketUserRole? exception) => new PacketUserRole(entity, httpStatusCode, message, exception);

        public static IPacketUserRole CreatePacket(EntityUserRole? entity) => CreatePacket(entity, System.Net.HttpStatusCode.OK, string.Empty, null);

        public static IPacketUserRole CreatePacket(string? message, ExceptionPacketUserRole? exception) => CreatePacket(null, System.Net.HttpStatusCode.InternalServerError, message, exception);

        public static IPacketUserRole CreatePacket(ExceptionPacketUserRole? exception) => CreatePacket(string.Empty, exception);

        #endregion
    }
}
