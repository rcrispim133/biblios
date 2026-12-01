using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Repositories.Impl;
using Br.Bibliography.Data.Repositories.Interfaces.Country;
using Br.Bibliography.Model.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Controllers.Interfaces;
using Br.Bibliography.Web.Packets.Impl;
using Br.Bibliography.Web.Packets.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Br.Bibliography.Web.Controllers.Impl
{
    [ApiController]
    [Route("api/country")]
    public class ControllerCountry : Controller<EntityCountry, IPacketCountry>, IControllerCountry
    {
        #region CONSTRUCTORS

        private ControllerCountry(IRepositoryCountryFacade repository) : base(repository) { }

        public ControllerCountry(Context context) : this(new RepositoryCountry()) { }

        #endregion

        #region FACTORY

        public static IControllerCountry CreateContext(Context context) => new ControllerCountry(context);

        #endregion

        #region CREATE

        [HttpPost]
        public override IPacketCountry? HandleCreate([FromBody]EntityCountry? entity) => PacketCountry.CreatePacket(new EntityCountry());

        #endregion

        #region READ

        [HttpGet("{key:int}")]
        public override IPacketCountry? HandleRead(int? key) => PacketCountry.CreatePacket(new EntityCountry());

        #endregion

        #region UPDATE

        [HttpPut]
        public override IPacketCountry? HandleUpdate(int? key, [FromBody] EntityCountry? entity) => PacketCountry.CreatePacket(new EntityCountry());

        #endregion

        #region DELETE

        [HttpDelete("{key:int}")]
        public override IPacketCountry? HandleDelete(int? key) => PacketCountry.CreatePacket(new EntityCountry());

        #endregion

        #region ENUMERABLE

        [HttpGet]
        public override IEnumerable<IPacketCountry>? HandleEnumerable() => []; // Repository.Enumerable()?.Select(entity => PacketCountry.CreatePacket(new EntityCountry()));

        #endregion
    }
}
