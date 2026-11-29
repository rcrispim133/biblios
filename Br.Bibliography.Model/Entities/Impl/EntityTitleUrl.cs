using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityTitleUrl : Entity<EntityTitleUrl>, IEntityTitleUrl
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyTitle { get; set; }

        public int? KeyUrl { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityTitle? EntityTitle { get; set; }

        public EntityUrl? EntityUrl { get; set; }

        #endregion

        #endregion
    }
}
