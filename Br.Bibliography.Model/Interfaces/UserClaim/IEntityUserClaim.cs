using Br.Bibliography.Model.Base;

namespace Br.Bibliography.Model.Interfaces.UserClaim
{
    public interface IEntityUserClaim : IEntity
    {
        string? ClaimType { get; set; }

        string? ClaimValue { get; set; }
    }
}
