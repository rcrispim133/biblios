using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.LectureCourse
{
    public interface IEntityLectureCourseEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityLectureCourse>? EnumerableLectureCourse { get; init; }
    }
}
