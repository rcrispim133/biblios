using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Interfaces.User;
using Br.Bibliography.Model.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Impl;
using Br.Bibliography.Web.Packets.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user")]
    public class ControllerUser : Controller<EntityUser, IPacketUser>, IControllerUser
    {
        #region CONSTRUCTOR

        private ControllerUser(IRepositoryUserFacade repository) : base(repository) { }

        public ControllerUser(Context context) : this(new RepositoryUser()) { }

        #endregion

        #region FACTORY

        public static IControllerUser CreateContext(Context context) => new ControllerUser(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUser? HandleCreate([FromBody] EntityUser? entity) => PacketUser.CreatePacket(new EntityUser());

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUser? HandleRead(int? key) => PacketUser.CreatePacket(new EntityUser());

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUser? HandleUpdate(int? key, [FromBody] EntityUser? entity) => PacketUser.CreatePacket(new EntityUser());

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUser? HandleDelete(int? key) => PacketUser.CreatePacket(new EntityUser());

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUser>? HandleEnumerable() => []; // Repository.Enumerable()?.Select(entity => PacketUser.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
