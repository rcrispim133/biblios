using Br.Bibliography.Model.Interfaces.Biblio;
using Br.Bibliography.Model.Interfaces.Title;

namespace Br.Bibliography.Model.Interfaces.TitleBiblio
{
    public interface IEntityTitleBiblioFacade :
        IEntityTitleBiblioKey,
        IEntityTitleCompose,
        IEntityBiblioCompose
    { }
}
