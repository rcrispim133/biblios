using Br.Bibliography.Model.Entities.Interfaces.User;
using Microsoft.AspNetCore.Identity;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityUser : IdentityUser<int>, IEntityUserFacade
    {
        #region Keys

        public int? Key { get; set; }

        public override int Id { get => Key ?? Util.Constants.Base.Constant.Math.Zero; set => Key = value; }

        #endregion

        #region Properties

        public override string? UserName { get; set; }

        public override string? Email { get; set; }

        public override bool EmailConfirmed { get; set; }

        public override string? PasswordHash { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityUserClaim>? EnumerableUserClaim { get; init; }
            = new HashSet<EntityUserClaim>();

        public IEnumerable<EntityUserRole>? EnumerableUserRole { get; init; }
            = new HashSet<EntityUserRole>();

        public IEnumerable<EntityUserLogin>? EnumerableUserLogin { get; init; }
            = new HashSet<EntityUserLogin>();

        #endregion

        #endregion

        #region Ignore

        public override string? NormalizedUserName { get; set; }

        public override string? NormalizedEmail { get; set; }

        public override string? SecurityStamp { get; set; }

        public override string? ConcurrencyStamp { get; set; }

        public override string? PhoneNumber { get; set; }

        public override bool PhoneNumberConfirmed { get; set; }

        public override bool TwoFactorEnabled { get; set; }

        public override DateTimeOffset? LockoutEnd { get; set; }

        public override bool LockoutEnabled { get; set; }
        
        public override int AccessFailedCount { get; set; }

        #endregion
    }
}
