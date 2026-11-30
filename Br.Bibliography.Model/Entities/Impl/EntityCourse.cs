using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Course;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityCourse : Entity<EntityCourse>, IEntityCourseFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyUnit { get; set; }

        public int? KeyPeriod { get; set; }

        public int? KeyCycle { get; set; }

        public int? KeyDuration { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityUnit? EntityUnit { get; set; }

        public EntityPeriod? EntityPeriod { get; set; }

        public EntityCycle? EntityCycle { get; set; }

        public EntityDuration? EntityDuration { get; set; }

        #endregion

        #region Associations

        public IEnumerable<EntityLectureCourse>? EnumerableLectureCourse { get; init; }
            = new HashSet<EntityLectureCourse>();

        #endregion

        #endregion
    }
}
