using Br.Bibliography.Model.Interfaces.Biblio;
using Br.Bibliography.Model.Interfaces.Lecture;

namespace Br.Bibliography.Model.Interfaces.BiblioLecture
{
    public interface IEntityBiblioLectureFacade :
        IEntityBiblioLectureKey,
        IEntityBiblioCompose,
        IEntityLectureCompose
    { }
}
