using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Unit
{
    public interface IEntityUnitCompose : IEntityCompose
    {
        int? KeyUnit { get; set; }

        EntityUnit? EntityUnit { get; set; }
    }
}
