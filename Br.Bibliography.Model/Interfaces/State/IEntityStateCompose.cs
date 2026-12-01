using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.State
{
    public interface IEntityStateCompose : IEntityCompose
    {
        int? KeyState { get; set; }

        EntityState? EntityState { get; set; }
    }
}
