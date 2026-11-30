using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Teacher;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityTeacher : Entity<EntityTeacher>, IEntityTeacherFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityLectureTeacher>? EnumerableLectureTeacher { get; init; }
            = new HashSet<EntityLectureTeacher>();

        #endregion

        #endregion
    }
}
