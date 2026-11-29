using Br.Bibliography.Data.Exceptions.Packets.Impl;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketUser : Packet<EntityUser>, IPacketUser
    {
        #region CONSTRUCTOR

        private PacketUser(EntityUser? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketUser? exception) : base(entity, httpStatusCode, message, exception)
        {
        }

        #endregion

        #region FACTORY

        private static IPacketUser CreatePacket(EntityUser? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketUser? exception) => new PacketUser(entity, httpStatusCode, message, exception);

        public static IPacketUser CreatePacket(EntityUser? entity) => CreatePacket(entity, System.Net.HttpStatusCode.OK, string.Empty, null);

        public static IPacketUser CreatePacket(string? message, ExceptionPacketUser? exception) => CreatePacket(null, System.Net.HttpStatusCode.InternalServerError, message, exception);

        public static IPacketUser CreatePacket(ExceptionPacketUser? exception) => CreatePacket(string.Empty, exception);

        #endregion
    }
}
