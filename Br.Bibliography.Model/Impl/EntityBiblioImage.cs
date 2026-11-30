using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.BiblioImage;

namespace Br.Bibliography.Model.Impl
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
