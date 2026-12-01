using Br.Bibliography.Model.Interfaces.Lecture;
using Br.Bibliography.Model.Interfaces.Teacher;

namespace Br.Bibliography.Model.Interfaces.LectureTeacher
{
    public interface IEntityLectureTeacherFacade :
        IEntityLectureTeacherKey,
        IEntityLectureCompose,
        IEntityTeacherCompose
    { }
}
