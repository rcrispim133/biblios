using Br.Bibliography.Model.Interfaces.Lecture;

namespace Br.Bibliography.Model.Interfaces.Effort
{
    public interface IEntityEffortFacade :
        IEntityEffortKey,
        IEntityEffortText,
        IEntityLectureEnumerable
    { }
}
