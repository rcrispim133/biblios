using Br.Bibliography.Data.Exceptions.Packets.Base;
using Br.Bibliography.Data.Exceptions.Packets.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Packets.Impl
{
    public class ExceptionPacketUserRole : ExceptionPacket<EntityUserRole>, IExceptionPacketUserRole
    {
        #region CONSTRUCTOR

        private ExceptionPacketUserRole(EntityUserRole? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionPacketUserRole CreateException(EntityUserRole? entity, string? message) => new ExceptionPacketUserRole(entity, message); // TODO: MESSAGE

        #endregion
    }
}
