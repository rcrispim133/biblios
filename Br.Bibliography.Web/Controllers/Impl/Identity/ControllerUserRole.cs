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
    [Route("api/user/role")]
    public class ControllerUserRole : ControllerBase<EntityUserRole, IPacketUserRole>, IControllerUserRole
    {
        #region PROPERTIES

        public required override IRepositoryBase<EntityUserRole> Repository { get; init; }

        #endregion

        #region CONSTRUCTOR

        private ControllerUserRole(IRepositoryUserRole repository)
        {
            Repository = repository;
        }

        public ControllerUserRole(Context context) : this(RepositoryUserRole.Factory(ContextUserRole.Factory(context))) { }

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUserRole? HandleCreate([FromBody] EntityUserRole? entity) => PacketUserRole.Factory(Repository.Create(entity), HttpStatusCode.OK);

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUserRole? HandleRead(int? key) => PacketUserRole.Factory(Repository.Read(key), HttpStatusCode.OK);

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUserRole? HandleUpdate(int? key, [FromBody] EntityUserRole? entity) => PacketUserRole.Factory(Repository.Update(key, entity), HttpStatusCode.OK);

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUserRole? HandleDelete(int? key) => PacketUserRole.Factory(Repository.Delete(key), HttpStatusCode.OK);

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUserRole>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketUserRole.Factory(Repository.Read(entity.Key), HttpStatusCode.OK));

        #endregion
    }
}
