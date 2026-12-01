using Br.Bibliography.Model.Base;

namespace Br.Bibliography.Model.Interfaces.UserLogin
{
    public interface IEntityUserLogin : IEntity
    {
        string LoginProvider { get; set; }

        string ProviderKey { get; set; }

        string? ProviderDisplayName { get; set; }
    }
}
