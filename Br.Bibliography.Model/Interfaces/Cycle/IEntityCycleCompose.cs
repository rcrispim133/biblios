using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Cycle
{
    public interface IEntityCycleCompose : IEntityCompose
    {
        int? KeyCycle { get; set; }

        EntityCycle? EntityCycle { get; set; }
    }
}
