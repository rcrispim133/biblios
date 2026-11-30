using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Year;

namespace Br.Bibliography.Model.Impl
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
