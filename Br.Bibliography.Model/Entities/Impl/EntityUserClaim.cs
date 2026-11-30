using Br.Bibliography.Model.Entities.Interfaces.UserClaim;
using Microsoft.AspNetCore.Identity;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityUserClaim : IdentityUserClaim<int>, IEntityUserClaimFacade
    {
        #region Keys

        public int? Key { get; set; }

        public override int Id { get => Key ?? Util.Constants.Base.Constant.Default.Key; set => Key = value; }

        #endregion

        #region Properties

        public override int UserId { get; set; }

        public override string? ClaimType { get; set; }

        public override string? ClaimValue { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityUser? EntityUser { get; set; }

        #endregion

        #endregion
    }
}
