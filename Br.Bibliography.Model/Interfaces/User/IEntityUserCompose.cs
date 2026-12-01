using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.User
{
    public interface IEntityUserCompose : IEntityCompose
    {
        int UserId { get; set; }

        EntityUser? EntityUser { get; set; }
    }
}
