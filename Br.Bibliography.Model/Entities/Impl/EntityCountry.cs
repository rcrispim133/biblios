using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Country;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityCountry : Entity<EntityCountry>, IEntityCountryFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityState>? EnumerableStates { get; init; }
            = new HashSet<EntityState>();

        #endregion

        #endregion
    }
}
