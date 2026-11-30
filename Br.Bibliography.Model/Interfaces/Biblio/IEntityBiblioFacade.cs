using Br.Bibliography.Model.Interfaces.BiblioAuthor;
using Br.Bibliography.Model.Interfaces.BiblioImage;
using Br.Bibliography.Model.Interfaces.BiblioLecture;
using Br.Bibliography.Model.Interfaces.TitleBiblio;

namespace Br.Bibliography.Model.Interfaces.Biblio
{
    public interface IEntityBiblioFacade :
        IEntityBiblioKey,
        IEntityBiblioAuthorEnumerable,
        IEntityTitleBiblioEnumerable,
        IEntityBiblioImageEnumerable,
        IEntityBiblioLectureEnumerable
    { }
}
