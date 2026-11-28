using Br.Bibliography.Model.Entities.Base.Interfaces;
using Br.Bibliography.Web.Packets.Base.Interfaces;
using System.Net;

namespace Br.Bibliography.Web.Packets.Base.Impl
{
    public abstract class PacketText<TEntity, TPacket> :
        PacketBase<TEntity, TPacket>, IPacketText<TEntity>
            where TPacket : IPacketText<TEntity>
            where TEntity : class, IEntityText<TEntity>, new()
    {
        #region Constructor

        protected PacketText(TEntity? payload, HttpStatusCode httpStatusCode) : base(payload, httpStatusCode)
        {
        }

        #endregion
    }
}
