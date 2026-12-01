using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.LectureTeacher
{
    public interface IEntityLectureTeacherEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityLectureTeacher>? EnumerableLectureTeacher { get; init; }
    }
}
