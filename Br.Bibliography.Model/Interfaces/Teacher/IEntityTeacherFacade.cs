using Br.Bibliography.Model.Interfaces.LectureTeacher;

namespace Br.Bibliography.Model.Interfaces.Teacher
{
    public interface IEntityTeacherFacade :
        IEntityTeacherKey,
        IEntityTeacherText,
        IEntityLectureTeacherEnumerable
    { }
}
