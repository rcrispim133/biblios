using Br.Bibliography.Model.Interfaces.Lecture;
using Br.Bibliography.Model.Interfaces.Pre;

namespace Br.Bibliography.Model.Interfaces.LecturePre
{
    public interface IEntityLecturePreFacade :
        IEntityLecturePreKey,
        IEntityLectureCompose,
        IEntityPreCompose
    { }
}
