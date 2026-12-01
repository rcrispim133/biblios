using Br.Bibliography.Model.Base;

namespace Br.Bibliography.Model.Interfaces.User
{
    public interface IEntityUser : IEntity
    {
        string? UserName { get; set; }

        string? Email { get; set; }

        bool EmailConfirmed { get; set; }

        string? PasswordHash { get; set; }
    }
}
