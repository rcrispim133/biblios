using Br.Bibliography.Util.Extensions.Impl;
using System.Net;

namespace Br.Bibliography.Web.Packets.Base
{
    public abstract class Packet : IPacket
    {
        #region Constructor

        protected Packet(HttpStatusCode httpStatusCode) => HttpStatusCode = httpStatusCode.ParseFromEnum();

        #endregion

        #region Properties

        public virtual int HttpStatusCode { get; init; }

        #endregion

        #region Factory

        public static IPacket Factory<TPacket>(HttpStatusCode code) where TPacket : class, IPacket, new() => new TPacket();

        #endregion
    }
}
