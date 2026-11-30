using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Year;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityYear : Entity<EntityYear>, IEntityYearFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityTitle>? EnumerableTitle { get; init; }
            = new HashSet<EntityTitle>();

        #endregion

        #endregion
    }
}
