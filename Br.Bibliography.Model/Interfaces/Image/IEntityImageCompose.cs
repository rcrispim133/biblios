using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Image
{
    public interface IEntityImageCompose : IEntityCompose
    {
        int? KeyImage { get; set; }

        EntityImage? EntityImage { get; set; }
    }
}
