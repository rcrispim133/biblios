using Br.Bibliography.Data.Exceptions.Packets.Base;
using Br.Bibliography.Data.Exceptions.Packets.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Packets.Impl
{
    public class ExceptionPacketUserLogin : ExceptionPacket<EntityUserLogin>, IExceptionPacketUserLogin
    {
        #region CONSTRUCTOR

        private ExceptionPacketUserLogin(EntityUserLogin? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionPacketUserLogin CreateException(EntityUserLogin? entity, string? message) => new ExceptionPacketUserLogin(entity, message); // TODO: MESSAGE

        #endregion
    }
}
