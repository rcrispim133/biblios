using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Impl;
using Br.Bibliography.Data.Repositories.Base.Interfaces;
using Br.Bibliography.Data.Repositories.Impl.Locals;
using Br.Bibliography.Data.Repositories.Interfaces.Locals;
using Br.Bibliography.Model.Entities.Impl.Locals;
using Br.Bibliography.Web.Controllers.Base.Impl;
using Br.Bibliography.Web.Controllers.Interfaces.Locals;
using Br.Bibliography.Web.Packets.Impl.Locals;
using Br.Bibliography.Web.Packets.Interfaces.Locals;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Br.Bibliography.Web.Controllers.Impl.Locals
{
    [ApiController]
    [Route("api/country")]
    public class ControllerCountry : ControllerText<EntityCountry, IPacketCountry>, IControllerCountry
    {
        #region PROPERTIES

        public required override IRepositoryBase<EntityCountry> Repository { get; init; }

        #endregion

        #region CONSTRUCTOR

        private ControllerCountry(IRepositoryCountry repository)
        {
            Repository = repository;
        }

        public ControllerCountry(Context context) : this(RepositoryCountry.Factory(ContextCountry.Factory(context))) { }

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketCountry? HandleCreate([FromBody]EntityCountry? entity) => PacketCountry.Factory(Repository.Create(entity), HttpStatusCode.OK);

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketCountry? HandleRead(int? key) => PacketCountry.Factory(Repository.Read(key), HttpStatusCode.OK);

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketCountry? HandleUpdate(int? key, [FromBody] EntityCountry? entity) => PacketCountry.Factory(Repository.Update(key, entity), HttpStatusCode.OK);

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketCountry? HandleDelete(int? key) => PacketCountry.Factory(Repository.Delete(key), HttpStatusCode.OK);

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketCountry>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketCountry.Factory(Repository.Read(entity.Key), HttpStatusCode.OK));

        #endregion
    }
}
