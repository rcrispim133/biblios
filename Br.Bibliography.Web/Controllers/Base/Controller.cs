using Br.Bibliography.Data.Repositories.Base;
using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Web.Packets.Base;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Base
{
    public abstract class Controller<TEntity, TPacket> :
        ControllerBase,
        IController<TEntity, TPacket>
        where TPacket : IPacket<TEntity>
        where TEntity : class, IEntity<TEntity>
    {
        #region CONSTRUCTOR

        protected Controller(IRepository<TEntity> repository)
        {
            Repository = repository;
        }

        #endregion

        #region PROPERTIES

        public virtual IRepository<TEntity> Repository { get; init; }

        #endregion

        #region CREATE

        public abstract TPacket? HandleCreate(TEntity? entity);

        #endregion

        #region READ

        public abstract TPacket? HandleRead(int? key);

        #endregion

        #region UPDATE

        public abstract TPacket? HandleUpdate(int? key, TEntity? entity);

        #endregion

        #region DELETE

        public abstract TPacket? HandleDelete(int? key);

        #endregion

        #region ENUMERABLE

        public abstract IEnumerable<TPacket>? HandleEnumerable();

        #endregion

        #region OPTIONS

        [HttpOptions]
        public IActionResult HandleOptions()
        {
            Response.Headers.Append("Allow", "GET, POST, PUT, DELETE, OPTIONS");
            return Ok();
        }

        #endregion
    }
}
