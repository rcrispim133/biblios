using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Interfaces.UserLogin;
using Br.Bibliography.Model.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Impl;
using Br.Bibliography.Web.Packets.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user/login")]
    public class ControllerUserLogin : Controller<EntityUserLogin, IPacketUserLogin>, IControllerUserLogin
    {
        #region CONSTRUCTOR

        private ControllerUserLogin(IRepositoryUserLoginFacade repository) : base(repository) { }

        public ControllerUserLogin(Context context) : this(new RepositoryUserLogin()) { }

        #endregion

        #region FACTORY

        public static IControllerUserLogin CreateContext(Context context) => new ControllerUserLogin(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUserLogin? HandleCreate([FromBody] EntityUserLogin? entity) => PacketUserLogin.CreatePacket(new EntityUserLogin());

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUserLogin? HandleRead(int? key) => PacketUserLogin.CreatePacket(new EntityUserLogin());

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUserLogin? HandleUpdate(int? key, [FromBody] EntityUserLogin? entity) => PacketUserLogin.CreatePacket(new EntityUserLogin());

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUserLogin? HandleDelete(int? key) => PacketUserLogin.CreatePacket(new EntityUserLogin());

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUserLogin>? HandleEnumerable() => []; // Repository.Enumerable()?.Select(entity => PacketUserLogin.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
