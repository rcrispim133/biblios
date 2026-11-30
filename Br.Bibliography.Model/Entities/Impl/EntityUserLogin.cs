using Br.Bibliography.Model.Entities.Interfaces.UserLogin;
using Microsoft.AspNetCore.Identity;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityUserLogin : IdentityUserLogin<int>, IEntityUserLoginFacade
    {
        #region Keys

        public int? Key { get; set; }

        public override int UserId { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityUser? EntityUser { get; set; }

        #endregion

        #endregion

        #region Properties

        public override string LoginProvider { get; set; } = default!;

        public override string ProviderKey { get; set; } = default!; // TODO: Relationship

        public override string? ProviderDisplayName { get; set; } = default!;

        #endregion
    }
}
