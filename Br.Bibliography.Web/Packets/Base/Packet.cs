using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Util.Extensions.Impl;
using System.Net;

namespace Br.Bibliography.Web.Packets.Base
{
    public abstract class Packet<TEntity> : IPacket<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region CONSTRUCTOR

        protected Packet(TEntity? entity, HttpStatusCode httpStatusCode, string? message, IException<TEntity>? exception)
        {
            HttpStatusCode = httpStatusCode.ParseFromEnum();
            Entity = entity;
            Message = message;
            Exception = exception;
        }

        #endregion

        #region PROPERTIES

        public virtual int HttpStatusCode { get; init; }

        public virtual TEntity? Entity { get; init; }

        public virtual string? Message { get; init; }

        public virtual IException<TEntity>? Exception { get; init; }

        #endregion
    }
}
