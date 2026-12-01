using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Course
{
    public interface IEntityCourseEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityCourse>? EnumerableCourse { get; init; }
    }
}
