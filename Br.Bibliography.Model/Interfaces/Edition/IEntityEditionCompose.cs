using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Edition
{
    public interface IEntityEditionCompose : IEntityCompose
    {
        int? KeyEdition { get; set; }

        EntityEdition? EntityEdition { get; set; }
    }
}
