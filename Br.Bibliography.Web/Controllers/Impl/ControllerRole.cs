using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Interfaces.Role;
using Br.Bibliography.Model.Impl;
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

        private ControllerRole(IRepositoryRoleFacade repository) : base (repository) { }

        public ControllerRole(Context context) : this(new RepositoryRole()) { }

        #endregion

        #region FACTORY

        public static IControllerRole CreateContext(Context context) => new ControllerRole(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketRole? HandleCreate([FromBody] EntityRole? entity) => PacketRole.CreatePacket(new EntityRole());

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketRole? HandleRead(int? key) => PacketRole.CreatePacket(new EntityRole());

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketRole? HandleUpdate(int? key, [FromBody] EntityRole? entity) => PacketRole.CreatePacket(new EntityRole());

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketRole? HandleDelete(int? key) => PacketRole.CreatePacket(new EntityRole());

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketRole>? HandleEnumerable() => []; // Repository.Enumerable()?.Select(entity => PacketRole.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
