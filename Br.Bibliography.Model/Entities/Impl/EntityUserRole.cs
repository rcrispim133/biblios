using Br.Bibliography.Model.Entities.Interfaces.UserRole;
using Microsoft.AspNetCore.Identity;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityUserRole : IdentityUserRole<int>, IEntityUserRoleFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityUser? EntityUser { get; set; }

        public EntityRole? EntityRole { get; set; }

        #endregion

        #endregion
    }
}
