using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Impl;
using Br.Bibliography.Data.Repositories.Base.Interfaces;
using Br.Bibliography.Data.Repositories.Impl.Identity;
using Br.Bibliography.Data.Repositories.Interfaces.Identity;
using Br.Bibliography.Model.Entities.Impl.Identity;
using Br.Bibliography.Util.Extensions.Impl;
using Br.Bibliography.Web.Controllers.Base.Impl;
using Br.Bibliography.Web.Controllers.Interfaces.Identity;
using Br.Bibliography.Web.Packets.Impl.Identity;
using Br.Bibliography.Web.Packets.Interfaces.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Br.Bibliography.Web.Controllers.Impl.Identity
{
    [ApiController]
    [Route("api/role")]
    public class ControllerRole : ControllerBase<EntityRole, IPacketRole>, IControllerRole
    {
        #region PROPERTIES

        public required override IRepositoryBase<EntityRole> Repository { get; init; }

        #endregion

        #region CONSTRUCTOR

        private ControllerRole(IRepositoryRole repository)
        {
            Repository = repository;
        }

        public ControllerRole(Context context) : this(RepositoryRole.Factory(ContextRole.Factory(context))) { }

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketRole? HandleCreate([FromBody] EntityRole? entity) => PacketRole.Factory(Repository.Create(entity), HttpStatusCode.OK);

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketRole? HandleRead(int? key) => PacketRole.Factory(Repository.Read(key), HttpStatusCode.OK);

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketRole? HandleUpdate(int? key, [FromBody] EntityRole? entity) => PacketRole.Factory(Repository.Update(key, entity), HttpStatusCode.OK);

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketRole? HandleDelete(int? key) => PacketRole.Factory(Repository.Delete(key), HttpStatusCode.OK);

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketRole>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketRole.Factory(Repository.Read(entity.Key), HttpStatusCode.OK));

        #endregion
    }
}
