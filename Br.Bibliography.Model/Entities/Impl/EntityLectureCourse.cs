namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityLectureCourse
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
