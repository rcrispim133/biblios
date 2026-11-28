using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Impl;
using Br.Bibliography.Data.Repositories.Base.Interfaces;
using Br.Bibliography.Data.Repositories.Impl.Identity;
using Br.Bibliography.Data.Repositories.Interfaces.Identity;
using Br.Bibliography.Model.Entities.Impl.Identity;
using Br.Bibliography.Web.Controllers.Base.Impl;
using Br.Bibliography.Web.Controllers.Interfaces.Identity;
using Br.Bibliography.Web.Packets.Impl.Identity;
using Br.Bibliography.Web.Packets.Interfaces.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Br.Bibliography.Web.Controllers.Impl.Identity
{
    [ApiController]
    [Route("api/user/claim")]
    public class ControllerUserClaim : ControllerBase<EntityUserClaim, IPacketUserClaim>, IControllerUserClaim
    {
        #region PROPERTIES

        public required override IRepositoryBase<EntityUserClaim> Repository { get; init; }

        #endregion

        #region CONSTRUCTOR

        private ControllerUserClaim(IRepositoryUserClaim repository)
        {
            Repository = repository;
        }

        public ControllerUserClaim(Context context) : this(RepositoryUserClaim.Factory(ContextUserClaim.Factory(context))) { }

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUserClaim? HandleCreate([FromBody] EntityUserClaim? entity) => PacketUserClaim.Factory(Repository.Create(entity), HttpStatusCode.OK);

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUserClaim? HandleRead(int? key) => PacketUserClaim.Factory(Repository.Read(key), HttpStatusCode.OK);

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUserClaim? HandleUpdate(int? key, [FromBody] EntityUserClaim? entity) => PacketUserClaim.Factory(Repository.Update(key, entity), HttpStatusCode.OK);

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUserClaim? HandleDelete(int? key) => PacketUserClaim.Factory(Repository.Delete(key), HttpStatusCode.OK);

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUserClaim>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketUserClaim.Factory(Repository.Read(entity.Key), HttpStatusCode.OK));

        #endregion
    }
}
