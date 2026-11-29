using Br.Bibliography.Data.Exceptions.Packets.Base;
using Br.Bibliography.Data.Exceptions.Packets.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Packets.Impl
{
    public class ExceptionPacketRole : ExceptionPacket<EntityRole>, IExceptionPacketRole
    {
        #region CONSTRUCTOR

        private ExceptionPacketRole(EntityRole? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionPacketRole CreateException(EntityRole? entity, string? message) => new ExceptionPacketRole(entity, message); // TODO: MESSAGE

        #endregion
    }
}
