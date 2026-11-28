using System.Net;

namespace Br.Bibliography.Web.Packets.Base
{
    public interface IPacket
    {
        #region Properties

        int HttpStatusCode { get; init; }

        #endregion
    }
}
