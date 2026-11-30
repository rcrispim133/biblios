using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Effort;

namespace Br.Bibliography.Model.Impl
{
    public class EntityEffort : Entity<EntityEffort>, IEntityEffortFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityLecture>? EnumerableLecture { get; init; }
            = new HashSet<EntityLecture>();

        #endregion

        #endregion
    }
}
