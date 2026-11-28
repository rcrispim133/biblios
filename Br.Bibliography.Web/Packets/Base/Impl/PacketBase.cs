using Br.Bibliography.Model.Entities.Base.Interfaces;
using Br.Bibliography.Web.Packets.Base.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Base.Impl
{
    public abstract class PacketBase<TEntity, TPacket> :
        Packet,
        IPacketBase<TEntity>
            where TPacket : IPacketBase<TEntity>
            where TEntity : class, IEntityBase<TEntity>, new()
    {
        #region Constructor

        private PacketBase(HttpStatusCode httpStatusCode) : base(httpStatusCode)
        {
        }

        protected PacketBase(TEntity? payload, HttpStatusCode httpStatusCode) : this(httpStatusCode)
        {
            Payload = payload;
        }

        #endregion

        #region Impl

        #region Compositions

        public virtual TEntity? Payload { get; init; }

        #endregion

        #endregion
    }
}
