using Br.Bibliography.Data.Repositories.Base.Interfaces;
using Br.Bibliography.Web.Packets.Base;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Base
{
    public interface IController<TEntity, TPacket>
        where TPacket : IPacket<TEntity>
        where TEntity : class
    {
        #region PROPERTIES

        IRepositoryBase<TEntity> Repository { get; init; }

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
