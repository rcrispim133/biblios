using Br.Bibliography.Model.Interfaces.Course;

namespace Br.Bibliography.Model.Interfaces.Cycle
{
    public interface IEntityCycleFacade :
        IEntityCycleKey,
        IEntityCycleText,
        IEntityCourseEnumerable
    { }
}
