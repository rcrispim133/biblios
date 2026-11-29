using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityBiblioAuthor : Entity<EntityBiblioAuthor>, IEntityBiblioAuthor
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyBiblio { get; set; }

        public int? KeyAuthor { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityBiblio? EntityBiblio { get; set; }

        public EntityAuthor? EntityAuthor { get; set; }

        #endregion

        #endregion
    }
}
