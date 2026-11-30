using Br.Bibliography.Model.Entities.Interfaces.Role;
using Microsoft.AspNetCore.Identity;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityRole : IdentityRole<int>, IEntityRoleFacade
    {
        #region Keys

        public int? Key { get; set; }

        public override int Id { get => Key ?? Util.Constants.Base.Constant.Default.Key; set => Key = value; }

        #endregion

        #region Properties

        public override string? Name { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityUserRole>? EnumerableUserRole { get; init; }
            = new HashSet<EntityUserRole>();

        #endregion

        #endregion

        #region Ignore

        public override string? NormalizedName { get; set; }

        public override string? ConcurrencyStamp { get; set; }

        #endregion
    }
}
