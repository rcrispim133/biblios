using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Disclaimer;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityDisclaimer : Entity<EntityDisclaimer>, IEntityDisclaimerFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Desc { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityTitle>? EnumerableTitle { get; init; }
            = new HashSet<EntityTitle>();

        #endregion

        #endregion
    }
}
