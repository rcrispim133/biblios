using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Impl;
using Br.Bibliography.Data.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Impl;
using Br.Bibliography.Web.Packets.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/role")]
    public class ControllerRole : Controller<EntityRole, IPacketRole>, IControllerRole
    {
        #region CONSTRUCTOR

        private ControllerRole(IRepositoryRole repository) : base (repository) { }

        public ControllerRole(Context context) : this(RepositoryRole.CreateRepository(ContextRole.CreateContext(context))) { }

        #endregion

        #region FACTORY

        public static IControllerRole CreateContext(Context context) => new ControllerRole(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketRole? HandleCreate([FromBody] EntityRole? entity) => PacketRole.CreatePacket(Repository.Create(entity));

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketRole? HandleRead(int? key) => PacketRole.CreatePacket(Repository.Read(key));

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketRole? HandleUpdate(int? key, [FromBody] EntityRole? entity) => PacketRole.CreatePacket(Repository.Update(key, entity));

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketRole? HandleDelete(int? key) => PacketRole.CreatePacket(Repository.Delete(key));

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketRole>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketRole.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
