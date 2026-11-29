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
    [Route("api/user/claim")]
    public class ControllerUserClaim : Controller<EntityUserClaim, IPacketUserClaim>, IControllerUserClaim
    {
        #region CONSTRUCTOR

        private ControllerUserClaim(IRepositoryUserClaim repository) : base(repository) { }

        public ControllerUserClaim(Context context) : this(RepositoryUserClaim.CreateRepository(ContextUserClaim.CreateContext(context))) { }

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUserClaim? HandleCreate([FromBody] EntityUserClaim? entity) => PacketUserClaim.CreatePacket(Repository.Create(entity), HttpStatusCode.OK);

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUserClaim? HandleRead(int? key) => PacketUserClaim.CreatePacket(Repository.Read(key), HttpStatusCode.OK);

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUserClaim? HandleUpdate(int? key, [FromBody] EntityUserClaim? entity) => PacketUserClaim.CreatePacket(Repository.Update(key, entity), HttpStatusCode.OK);

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUserClaim? HandleDelete(int? key) => PacketUserClaim.CreatePacket(Repository.Delete(key), HttpStatusCode.OK);

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUserClaim>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketUserClaim.CreatePacket(Repository.Read(entity.Key), HttpStatusCode.OK));

        #endregion
    }
}
