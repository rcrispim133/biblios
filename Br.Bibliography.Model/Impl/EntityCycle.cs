using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Cycle;

namespace Br.Bibliography.Model.Impl
{
    public class EntityCycle : Entity<EntityCycle>, IEntityCycleFacade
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
