using Br.Bibliography.Data.Repositories.Base;
using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Web.Packets.Base;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Base
{
    public interface IController<TEntity, TPacket>
        where TPacket : IPacket<TEntity>
        where TEntity : class, IEntity<TEntity>
    {
        #region PROPERTIES

        IRepository<TEntity> Repository { get; init; }

        #endregion

        #region CREATE

        TPacket? HandleCreate(TEntity? entity);

        #endregion

        #region READ

        TPacket? HandleRead(int? key);

        #endregion

        #region UPDATE

        TPacket? HandleUpdate(int? key, TEntity? entity);

        #endregion

        #region DELETE

        TPacket? HandleDelete(int? key);

        #endregion

        #region ENUMERABLE

        IEnumerable<TPacket>? HandleEnumerable();

        #endregion

        #region OPTIONS

        IActionResult HandleOptions();

        #endregion
    }
}
