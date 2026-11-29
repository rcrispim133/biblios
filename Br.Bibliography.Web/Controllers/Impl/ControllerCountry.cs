using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Impl;
using Br.Bibliography.Data.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Impl;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/country")]
    public class ControllerCountry : Controller<EntityCountry, PacketCountry>, IControllerCountry
    {
        #region CONSTRUCTORS

        private ControllerCountry(IRepositoryCountry repository) : base(repository) { }

        public ControllerCountry(Context context) : this(RepositoryCountry.Factory(ContextCountry.Factory(context))) { }

        #endregion

        #region FACTORY

        public static ControllerCountry Factory(Context context) => new(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override PacketCountry? HandleCreate([FromBody]EntityCountry? entity) => PacketCountry.Factory(Repository.Create(entity), HttpStatusCode.OK);

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override PacketCountry? HandleRead(int? key) => PacketCountry.Factory(Repository.Read(key), HttpStatusCode.OK);

        #endregion

        #region UPDATE

        [HttpPut]
        public override PacketCountry? HandleUpdate(int? key, [FromBody] EntityCountry? entity) => PacketCountry.Factory(Repository.Update(key, entity), HttpStatusCode.OK);

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override PacketCountry? HandleDelete(int? key) => PacketCountry.Factory(Repository.Delete(key), HttpStatusCode.OK);

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<PacketCountry>? HandleEnumerable() => Repository.Enumerable()?.Select(entity => PacketCountry.Factory(Repository.Read(entity.Key), HttpStatusCode.OK));

        #endregion
    }
}
