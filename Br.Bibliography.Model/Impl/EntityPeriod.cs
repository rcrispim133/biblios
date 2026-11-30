using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Period;

namespace Br.Bibliography.Model.Impl
{
    public class EntityPeriod : Entity<EntityPeriod>, IEntityPeriodFacade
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
