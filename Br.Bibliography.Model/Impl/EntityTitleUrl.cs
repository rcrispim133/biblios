using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.TitleUrl;

namespace Br.Bibliography.Model.Impl
{
    public class EntityTitleUrl : Entity<EntityTitleUrl>, IEntityTitleUrlFacade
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
