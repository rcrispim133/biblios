using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.BiblioImage;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityBiblioImage : Entity<EntityBiblioImage>, IEntityBiblioImageFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyBiblio { get; set; }

        public int? KeyImage { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityBiblio? EntityBiblio { get; set; }

        public EntityImage? EntityImage { get; set; }

        #endregion

        #endregion
    }
}
