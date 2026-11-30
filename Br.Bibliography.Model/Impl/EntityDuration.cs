using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Duration;

namespace Br.Bibliography.Model.Impl
{
    public class EntityDuration : Entity<EntityDuration>, IEntityDurationFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityCourse>? EnumerableCourse { get; init; }
            = new HashSet<EntityCourse>();

        #endregion

        #endregion
    }
}
