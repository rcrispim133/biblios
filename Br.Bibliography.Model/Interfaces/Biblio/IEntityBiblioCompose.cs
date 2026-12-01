using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Biblio
{
    public interface IEntityBiblioCompose : IEntityCompose
    {
        int? KeyBiblio { get; set; }

        EntityBiblio? EntityBiblio { get; set; }
    }
}
