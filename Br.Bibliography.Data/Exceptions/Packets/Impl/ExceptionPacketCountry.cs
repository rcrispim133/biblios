using Br.Bibliography.Data.Exceptions.Packets.Base;
using Br.Bibliography.Data.Exceptions.Packets.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Exceptions.Packets.Impl
{
    public class ExceptionPacketCountry : ExceptionPacket<EntityCountry>, IExceptionPacketCountry
    {
        #region CONSTRUCTOR

        private ExceptionPacketCountry(EntityCountry? entity, string? message) : base(entity, message)
        {
        }

        #endregion

        #region THROW

        public static ExceptionPacketCountry CreateException(EntityCountry? entity, string? message) => new ExceptionPacketCountry(entity, message); // TODO: MESSAGE

        #endregion
    }
}
