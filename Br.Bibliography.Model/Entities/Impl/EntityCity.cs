using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.City;

namespace Br.Bibliography.Model.Entities.Impl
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
