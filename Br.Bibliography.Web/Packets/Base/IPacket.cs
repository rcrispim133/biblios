namespace Br.Bibliography.Web.Packets.Base
{
    public interface IPacket<TPayload> where TPayload : class
    {
        #region Properties

        int HttpStatusCode { get; init; }

        TPayload? Payload { get; init; }

        #endregion
    }
}
