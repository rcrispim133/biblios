using Br.Bibliography.Model.Interfaces.Course;
using Br.Bibliography.Model.Interfaces.Lecture;

namespace Br.Bibliography.Model.Interfaces.LectureCourse
{
    public interface IEntityLectureCourseFacade :
        IEntityLectureCourseKey,
        IEntityLectureCompose,
        IEntityCourseCompose
    { }
}
