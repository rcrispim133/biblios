using Br.Bibliography.Model.Interfaces.BiblioLecture;
using Br.Bibliography.Model.Interfaces.Credit;
using Br.Bibliography.Model.Interfaces.Effort;
using Br.Bibliography.Model.Interfaces.LectureCourse;
using Br.Bibliography.Model.Interfaces.LecturePre;
using Br.Bibliography.Model.Interfaces.LectureTeacher;
using Br.Bibliography.Model.Interfaces.Section;
using Br.Bibliography.Model.Interfaces.Type;
using Br.Bibliography.Model.Interfaces.Work;

namespace Br.Bibliography.Model.Interfaces.Lecture
{
    public interface IEntityLectureFacade :
        IEntityLectureKey,
        IEntityCreditCompose,
        IEntityWorkCompose,
        IEntityEffortCompose,
        IEntityTypeCompose,
        IEntityLectureAcronym,
        IEntityLectureText,
        IEntityLecture,
        IEntitySectionEnumerable,
        IEntityBiblioLectureEnumerable,
        IEntityLecturePreEnumerable,
        IEntityLectureCourseEnumerable,
        IEntityLectureTeacherEnumerable
    { }
}
