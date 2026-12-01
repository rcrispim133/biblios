using Br.Bibliography.Model.Interfaces.Biblio;
using Br.Bibliography.Model.Interfaces.Image;

namespace Br.Bibliography.Model.Interfaces.BiblioImage
{
    public interface IEntityBiblioImageFacade :
        IEntityBiblioImageKey,
        IEntityBiblioCompose,
        IEntityImageCompose
    { }
}
