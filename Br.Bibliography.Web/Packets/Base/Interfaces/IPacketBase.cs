using Br.Bibliography.Model.Entities.Base.Interfaces;

namespace Br.Bibliography.Web.Packets.Base.Interfaces
{
    public interface IPacketBase<TEntity> : IPacket where TEntity : class, IEntityBase<TEntity>, new()
    {
        #region Impl

        #region Compositions

        TEntity? Payload { get; init; }

        #endregion

        #endregion
    }
}
