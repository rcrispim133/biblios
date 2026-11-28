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
    [Route("api/user")]
    public class ControllerUser : ControllerBase<EntityUser, IPacketUser>, IControllerUser
    {
        #region PROPERTIES

        public required override IRepositoryBase<EntityUser> Repository { get; init; }

        #endregion

        #region CONSTRUCTOR

        private ControllerUser(IRepositoryUser repository)
        {
            Repository = repository;
        }

        public ControllerUser(Context context) : this(RepositoryUser.Factory(ContextUser.Factory(context))) { }

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketUser? HandleCreate([FromBody] EntityUser? entity) => PacketUser.Factory(Repository.Create(entity), HttpStatusCode.OK);

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketUser? HandleRead(int? key) => PacketUser.Factory(Repository.Read(key), HttpStatusCode.OK);

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketUser? HandleUpdate(int? key, [FromBody] EntityUser? entity) => PacketUser.Factory(Repository.Update(key, entity), HttpStatusCode.OK);

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketUser? HandleDelete(int? key) => PacketUser.Factory(Repository.Delete(key), HttpStatusCode.OK);

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketUser>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketUser.Factory(Repository.Read(entity.Key), HttpStatusCode.OK));

        #endregion
    }
}
