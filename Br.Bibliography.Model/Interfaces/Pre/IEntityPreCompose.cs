using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Pre
{
    public interface IEntityPreCompose : IEntityCompose
    {
        int? KeyPre { get; set; }

        EntityPre? EntityPre { get; set; }
    }
}
