using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Title
{
    public interface IEntityTitleCompose : IEntityCompose
    {
        int? KeyTitle { get; set; }

        EntityTitle? EntityTitle { get; set; }
    }
}
