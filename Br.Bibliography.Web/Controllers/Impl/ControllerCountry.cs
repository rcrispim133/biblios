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
    [Route("api/country")]
    public class ControllerCountry : Controller<EntityCountry, IPacketCountry>, IControllerCountry
    {
        #region CONSTRUCTORS

        private ControllerCountry(IRepositoryCountry repository) : base(repository) { }

        public ControllerCountry(Context context) : this(RepositoryCountry.CreateRepository(ContextCountry.CreateContext(context))) { }

        #endregion

        #region FACTORY

        public static IControllerCountry CreateContext(Context context) => new ControllerCountry(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketCountry? HandleCreate([FromBody]EntityCountry? entity) => PacketCountry.CreatePacket(Repository.Create(entity), HttpStatusCode.OK);

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketCountry? HandleRead(int? key) => PacketCountry.CreatePacket(Repository.Read(key), HttpStatusCode.OK);

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketCountry? HandleUpdate(int? key, [FromBody] EntityCountry? entity) => PacketCountry.CreatePacket(Repository.Update(key, entity), HttpStatusCode.OK);

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketCountry? HandleDelete(int? key) => PacketCountry.CreatePacket(Repository.Delete(key), HttpStatusCode.OK);

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketCountry>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketCountry.CreatePacket(Repository.Read(entity.Key), HttpStatusCode.OK));

        #endregion
    }
}
