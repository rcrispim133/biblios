using Br.Bibliography.Model.Interfaces.Course;

namespace Br.Bibliography.Model.Interfaces.Period
{
    public interface IEntityPeriodFacade :
        IEntityPeriodKey,
        IEntityPeriodText,
        IEntityCourseEnumerable
    { }
}
