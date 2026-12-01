using Br.Bibliography.Model.Interfaces.Course;

namespace Br.Bibliography.Model.Interfaces.Duration
{
    public interface IEntityDurationFacade :
        IEntityDurationKey,
        IEntityDurationText,
        IEntityCourseEnumerable
    { }
}
