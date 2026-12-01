using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Duration
{
    public interface IEntityDurationCompose : IEntityCompose
    {
        int? KeyDuration { get; set; }

        EntityDuration? EntityDuration { get; set; }
    }
}
