using Br.Bibliography.Model.Interfaces.Cycle;
using Br.Bibliography.Model.Interfaces.Duration;
using Br.Bibliography.Model.Interfaces.LectureCourse;
using Br.Bibliography.Model.Interfaces.Period;
using Br.Bibliography.Model.Interfaces.Unit;

namespace Br.Bibliography.Model.Interfaces.Course
{
    public interface IEntityCourseFacade :
        IEntityCourseKey,
        IEntityCourseText,
        IEntityUnitCompose,
        IEntityPeriodCompose,
        IEntityCycleCompose,
        IEntityDurationCompose,
        IEntityLectureCourseEnumerable
    { }
}
