using Br.Bibliography.Model.Interfaces.UserRole;
using Microsoft.AspNetCore.Identity;

namespace Br.Bibliography.Model.Impl
{
    public class EntityUserRole : IdentityUserRole<int>, IEntityUserRoleFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyRole { get; set; } // TODO: BUILDER EF FK

        #endregion

        #region Impl

        #region Compositions

        public EntityUser? EntityUser { get; set; }

        public EntityRole? EntityRole { get; set; }

        #endregion

        #endregion
    }
}
