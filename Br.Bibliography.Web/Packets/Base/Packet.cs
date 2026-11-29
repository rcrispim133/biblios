using Br.Bibliography.Util.Extensions.Impl;
using System.Net;

namespace Br.Bibliography.Web.Packets.Base
{
    public abstract class Packet<TPayload> : IPacket<TPayload> where TPayload : class
    {
        #region Constructor

        protected Packet(TPayload? payload, HttpStatusCode httpStatusCode)
        {
            HttpStatusCode = httpStatusCode.ParseFromEnum();
            Payload = payload;
        }

        #endregion

        #region Properties

        public virtual int HttpStatusCode { get; init; }

        public virtual TPayload? Payload { get; init; }

        #endregion

        #region Factory

        public static IPacket<TPayload> Factory<TPacket>(TPayload? payload, HttpStatusCode code) where TPacket : class, IPacket<TPayload>, new() => new TPacket();

        #endregion
    }
}
