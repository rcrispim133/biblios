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
    [Route("api/user/login")]
    public class ControllerUserLogin : Controller<EntityUserLogin, IPacketUserLogin>, IControllerUserLogin
    {
        #region CONSTRUCTOR

        private ControllerUserLogin(IRepositoryUserLogin repository) : base(repository) { }

        public ControllerUserLogin(Context context) : this(RepositoryUserLogin.CreateRepository(ContextUserLogin.CreateContext(context))) { }

        #endregion

        #region FACTORY

        public static IControllerUserLogin CreateContext(Context context) => new ControllerUserLogin(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUserLogin? HandleCreate([FromBody] EntityUserLogin? entity) => PacketUserLogin.CreatePacket(Repository.Create(entity));

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUserLogin? HandleRead(int? key) => PacketUserLogin.CreatePacket(Repository.Read(key));

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUserLogin? HandleUpdate(int? key, [FromBody] EntityUserLogin? entity) => PacketUserLogin.CreatePacket(Repository.Update(key, entity));

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUserLogin? HandleDelete(int? key) => PacketUserLogin.CreatePacket(Repository.Delete(key));

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUserLogin>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketUserLogin.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
