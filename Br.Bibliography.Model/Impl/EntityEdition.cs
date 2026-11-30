using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Edition;

namespace Br.Bibliography.Model.Impl
{
    public class EntityEdition : Entity<EntityEdition>, IEntityEditionFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityTitle>? EnumerableTitle { get; init; }
            = new HashSet<EntityTitle>();

        #endregion

        #endregion
    }
}
