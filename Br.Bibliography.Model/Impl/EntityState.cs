using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.State;

namespace Br.Bibliography.Model.Impl
{
    public class EntityState : Entity<EntityState>, IEntityStateFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyCountry { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityCountry? EntityCountry { get; set; }

        #endregion

        #region Associations

        public IEnumerable<EntityCity>? EnumerableCity { get; init; }
            = new HashSet<EntityCity>();

        #endregion

        #endregion
    }
}
