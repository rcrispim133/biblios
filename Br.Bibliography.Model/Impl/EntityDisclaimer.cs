using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Disclaimer;

namespace Br.Bibliography.Model.Impl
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
