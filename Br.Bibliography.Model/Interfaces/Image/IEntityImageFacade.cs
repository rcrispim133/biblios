using Br.Bibliography.Model.Interfaces.BiblioImage;

namespace Br.Bibliography.Model.Interfaces.Image
{
    public interface IEntityImageFacade :
        IEntityImageKey,
        IEntityImageText,
        IEntityImageRaw,
        IEntityBiblioImageEnumerable
    { }
}
