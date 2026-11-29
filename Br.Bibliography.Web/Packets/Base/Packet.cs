using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Util.Extensions.Impl;
using System.Net;

namespace Br.Bibliography.Web.Packets.Base
{
    public abstract class Packet<TEntity> : IPacket<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region CONSTRUCTOR

        protected Packet(TEntity? entity, HttpStatusCode httpStatusCode)
        {
            HttpStatusCode = httpStatusCode.ParseFromEnum();
            Entity = entity;
        }

        #endregion

        #region PROPERTIES

        public virtual int HttpStatusCode { get; init; }

        public virtual TEntity? Entity { get; init; }

        #endregion
    }
}
