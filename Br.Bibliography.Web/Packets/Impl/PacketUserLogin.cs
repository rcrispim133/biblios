using Br.Bibliography.Data.Exceptions.Packets.Impl;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Packets.Base;
using Br.Bibliography.Web.Packets.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Impl
{
    public class PacketUserLogin : Packet<EntityUserLogin>, IPacketUserLogin
    {
        #region CONSTRUCTOR

        private PacketUserLogin(EntityUserLogin? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketUserLogin? exception) : base(entity, httpStatusCode, message, exception)
        {
        }

        #endregion

        #region FACTORY

        private static IPacketUserLogin CreatePacket(EntityUserLogin? entity, HttpStatusCode httpStatusCode, string? message, ExceptionPacketUserLogin? exception) => new PacketUserLogin(entity, httpStatusCode, message, exception);

        public static IPacketUserLogin CreatePacket(EntityUserLogin? entity) => CreatePacket(entity, System.Net.HttpStatusCode.OK, string.Empty, null);

        public static IPacketUserLogin CreatePacket(string? message, ExceptionPacketUserLogin? exception) => CreatePacket(null, System.Net.HttpStatusCode.InternalServerError, message, exception);

        public static IPacketUserLogin CreatePacket(ExceptionPacketUserLogin? exception) => CreatePacket(string.Empty, exception);

        #endregion
    }
}
