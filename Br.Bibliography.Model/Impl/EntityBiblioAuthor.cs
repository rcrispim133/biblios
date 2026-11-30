using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.BiblioAuthor;

namespace Br.Bibliography.Model.Impl
{
    public class EntityBiblioAuthor : Entity<EntityBiblioAuthor>, IEntityBiblioAuthorFacade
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
