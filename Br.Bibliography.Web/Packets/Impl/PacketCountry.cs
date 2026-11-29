using Br.Bibliography.Data.Exceptions.Packets.Impl;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketCountry : Packet<EntityCountry>, IPacketCountry
    {
        #region CONSTRUCTOR

        private PacketCountry(EntityCountry? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketCountry? exception) : base(entity, httpStatusCode, message, exception)
        {
        }

        #endregion

        #region FACTORY

        private static IPacketCountry CreatePacket(EntityCountry? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketCountry? exception) => new PacketCountry(entity, httpStatusCode, message, exception);

        public static IPacketCountry CreatePacket(EntityCountry? entity) => CreatePacket(entity, System.Net.HttpStatusCode.OK, string.Empty, null);

        public static IPacketCountry CreatePacket(string? message, ExceptionPacketCountry? exception) => CreatePacket(null, System.Net.HttpStatusCode.InternalServerError, message, exception);

        public static IPacketCountry CreatePacket(ExceptionPacketCountry? exception) => CreatePacket(string.Empty, exception);

        #endregion
    }
}
