namespace Br.Bibliography.Web.Packets.Base
{
    public interface IPacket<TEntity> where TEntity : class
    {
        #region PROPERTIES

        int HttpStatusCode { get; init; }

        TEntity? Entity { get; init; }

        #endregion
    }
}
