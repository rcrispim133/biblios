using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Detail;

namespace Br.Bibliography.Model.Impl
{
    public class EntityDetail : Entity<EntityDetail>, IEntityDetailFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntitySection>? EnumerableSection { get; init; }
            = new HashSet<EntitySection>();

        #endregion

        #endregion
    }
}
