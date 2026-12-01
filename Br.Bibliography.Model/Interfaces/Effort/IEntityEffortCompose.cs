using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Effort
{
    public interface IEntityEffortCompose : IEntityCompose
    {
        int? KeyEffort { get; set; }

        EntityEffort? EntityEffort { get; set; }
    }
}
