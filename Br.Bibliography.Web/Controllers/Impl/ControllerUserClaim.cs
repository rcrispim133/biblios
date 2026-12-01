using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Interfaces.UserClaim;
using Br.Bibliography.Model.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Impl;
using Br.Bibliography.Web.Packets.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/user/claim")]
    public class ControllerUserClaim : Controller<EntityUserClaim, IPacketUserClaim>, IControllerUserClaim
    {
        #region CONSTRUCTOR

        private ControllerUserClaim(IRepositoryUserClaimFacade repository) : base(repository) { }

        public ControllerUserClaim(Context context) : this(new RepositoryUserClaim()) { }

        #endregion

        #region FACTORY

        public static IControllerUserClaim CreateContext(Context context) => new ControllerUserClaim(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUserClaim? HandleCreate([FromBody] EntityUserClaim? entity) => PacketUserClaim.CreatePacket(new EntityUserClaim());

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUserClaim? HandleRead(int? key) => PacketUserClaim.CreatePacket(new EntityUserClaim());

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUserClaim? HandleUpdate(int? key, [FromBody] EntityUserClaim? entity) => PacketUserClaim.CreatePacket(new EntityUserClaim());

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUserClaim? HandleDelete(int? key) => PacketUserClaim.CreatePacket(new EntityUserClaim());

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUserClaim>? HandleEnumerable() => []; // Repository.Enumerable()?.Select(entity => PacketUserClaim.CreatePacket(Repository.Read(entity.Key)));

        #endregion
    }
}
