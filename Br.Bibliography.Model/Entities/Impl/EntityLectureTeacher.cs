using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.LectureTeacher;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityLectureTeacher: Entity<EntityLectureTeacher>, IEntityLectureTeacherFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyLecture { get; set; }

        public int? KeyTeacher { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityLecture? EntityLecture { get; set; }

        public EntityTeacher? EntityTeacher { get; set; }

        #endregion

        #endregion
    }
}
