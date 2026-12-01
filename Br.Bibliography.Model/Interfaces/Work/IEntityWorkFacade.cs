using Br.Bibliography.Model.Interfaces.Lecture;

namespace Br.Bibliography.Model.Interfaces.Work
{
    public interface IEntityWorkFacade :
        IEntityWorkKey,
        IEntityWorkText,
        IEntityLectureEnumerable
    { }
}
