using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Section
{
    public interface IEntitySectionCompose : IEntityCompose
    {
        int? KeySection { get; set; }

        EntitySection? EntitySection { get; set; }
    }
}
