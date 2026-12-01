using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Detail
{
    public interface IEntityDetailCompose : IEntityCompose
    {
        int? KeyDetail { get; set; }

        EntityDetail? EntityDetail { get; set; }
    }
}
