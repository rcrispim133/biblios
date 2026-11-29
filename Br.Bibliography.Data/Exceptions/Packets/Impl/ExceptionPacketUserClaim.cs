using Br.Bibliography.Data.Exceptions.Packets.Base;
using Br.Bibliography.Data.Exceptions.Packets.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Packets.Impl
{
    public class ExceptionPacketUserClaim : ExceptionPacket<EntityUserClaim>, IExceptionPacketUserClaim
    {
        #region CONSTRUCTOR

        private ExceptionPacketUserClaim(EntityUserClaim? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionPacketUserClaim CreateException(EntityUserClaim? entity, string? message) => new ExceptionPacketUserClaim(entity, message); // TODO: MESSAGE

        #endregion
    }
}
