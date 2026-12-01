using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Work
{
    public interface IEntityWorkCompose : IEntityCompose
    {
        int? KeyWork { get; set; }

        EntityWork? EntityWork { get; set; }
    }
}
