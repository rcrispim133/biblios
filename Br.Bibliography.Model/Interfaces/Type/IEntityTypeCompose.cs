using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Type
{
    public interface IEntityTypeCompose : IEntityCompose
    {
        int? KeyType { get; set; }

        EntityType? EntityType { get; set; }
    }
}
