using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Interfaces.UserRole;
using Br.Bibliography.Model.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Impl;
using Br.Bibliography.Web.Packets.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user/role")]
    public class ControllerUserRole : Controller<EntityUserRole, IPacketUserRole>, IControllerUserRole
    {
        #region CONSTRUCTOR

        private ControllerUserRole(IRepositoryUserRoleFacade repository) : base(repository) { }

        public ControllerUserRole(Context context) : this(new RepositoryUserRole()) { }

        #endregion

        #region FACTORY

        public static IControllerUserRole CreateContext(Context context) => new ControllerUserRole(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUserRole? HandleCreate([FromBody] EntityUserRole? entity) => PacketUserRole.CreatePacket(new EntityUserRole());

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUserRole? HandleRead(int? key) => PacketUserRole.CreatePacket(new EntityUserRole());

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUserRole? HandleUpdate(int? key, [FromBody] EntityUserRole? entity) => PacketUserRole.CreatePacket(new EntityUserRole());

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUserRole? HandleDelete(int? key) => PacketUserRole.CreatePacket(new EntityUserRole());

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUserRole>? HandleEnumerable() => []; // Repository.Enumerable()?.Select(entity => PacketUserRole.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
