using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.TitleBiblio;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityTitleBiblio : Entity<EntityTitleBiblio>, IEntityTitleBiblioFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyTitle { get; set; }

        public int? KeyBiblio { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityTitle? EntityTitle { get; set; }

        public EntityBiblio? EntityBiblio { get; set; }

        #endregion

        #endregion
    }
}
