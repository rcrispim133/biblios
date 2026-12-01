using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Period
{
    public interface IEntityPeriodCompose : IEntityCompose
    {
        int? KeyPeriod { get; set; }

        EntityPeriod? EntityPeriod { get; set; }
    }
}
