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
    [Route("api/user")]
    public class ControllerUser : Controller<EntityUser, IPacketUser>, IControllerUser
    {
        #region CONSTRUCTOR

        private ControllerUser(IRepositoryUser repository) : base(repository) { }

        public ControllerUser(Context context) : this(RepositoryUser.CreateRepository(ContextUser.CreateContext(context))) { }

        #endregion

        #region FACTORY

        public static IControllerUser CreateContext(Context context) => new ControllerUser(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUser? HandleCreate([FromBody] EntityUser? entity) => PacketUser.CreatePacket(Repository.Create(entity));

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUser? HandleRead(int? key) => PacketUser.CreatePacket(Repository.Read(key));

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUser? HandleUpdate(int? key, [FromBody] EntityUser? entity) => PacketUser.CreatePacket(Repository.Update(key, entity));

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUser? HandleDelete(int? key) => PacketUser.CreatePacket(Repository.Delete(key));

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUser>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketUser.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
