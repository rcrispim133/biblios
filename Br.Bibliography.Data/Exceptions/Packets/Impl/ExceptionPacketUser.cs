using Br.Bibliography.Data.Exceptions.Packets.Base;
using Br.Bibliography.Data.Exceptions.Packets.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Packets.Impl
{
    public class ExceptionPacketUser : ExceptionPacket<EntityUser>, IExceptionPacketUser
    {
        #region CONSTRUCTOR

        private ExceptionPacketUser(EntityUser? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionPacketUser CreateException(EntityUser? entity, string? message) => new ExceptionPacketUser(entity, message); // TODO: MESSAGE

        #endregion
    }
}
