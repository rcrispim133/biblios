using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.City;

namespace Br.Bibliography.Model.Impl
{
    public class EntityCity : Entity<EntityCity>, IEntityCityFacade
    {
        #region Keys

        public int? Key { get; set; }


        public int? KeyState { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityState? EntityState { get; set; }

        #endregion

        #region Associations

        public IEnumerable<EntityPublisher>? EnumerablePublisher { get; init; }
            = new HashSet<EntityPublisher>();

        #endregion

        #endregion
    }
}
