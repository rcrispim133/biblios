using Br.Bibliography.Model.Interfaces.Lecture;

namespace Br.Bibliography.Model.Interfaces.Type
{
    public interface IEntityTypeFacade :
        IEntityTypeKey,
        IEntityTypeText,
        IEntityLectureEnumerable
    { }
}
