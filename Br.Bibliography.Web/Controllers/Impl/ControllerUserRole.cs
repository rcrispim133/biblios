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
using System.Net;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user/role")]
    public class ControllerUserRole : Controller<EntityUserRole, IPacketUserRole>, IControllerUserRole
    {
        #region CONSTRUCTOR

        private ControllerUserRole(IRepositoryUserRole repository) : base(repository) { }

        public ControllerUserRole(Context context) : this(RepositoryUserRole.CreateRepository(ContextUserRole.CreateContext(context))) { }

        #endregion

        #region FACTORY

        public static IControllerUserRole CreateContext(Context context) => new ControllerUserRole(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUserRole? HandleCreate([FromBody] EntityUserRole? entity) => PacketUserRole.CreatePacket(Repository.Create(entity));

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUserRole? HandleRead(int? key) => PacketUserRole.CreatePacket(Repository.Read(key));

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUserRole? HandleUpdate(int? key, [FromBody] EntityUserRole? entity) => PacketUserRole.CreatePacket(Repository.Update(key, entity));

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUserRole? HandleDelete(int? key) => PacketUserRole.CreatePacket(Repository.Delete(key));

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUserRole>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketUserRole.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
