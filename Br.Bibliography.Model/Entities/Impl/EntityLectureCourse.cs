using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.LectureCourse;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityLectureCourse : Entity<EntityLectureCourse>, IEntityLectureCourseFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyLecture { get; set; }

        public int? KeyCourse { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityLecture? EntityLecture { get; set; }

        public EntityCourse? EntityCourse { get; set; }

        #endregion

        #endregion
    }
}
