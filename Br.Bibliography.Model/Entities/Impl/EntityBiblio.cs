using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Biblio;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityBiblio : Entity<EntityBiblio>, IEntityBiblioFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityBiblioAuthor>? EnumerableBiblioAuthor { get; init; }
            = new HashSet<EntityBiblioAuthor>();

        public IEnumerable<EntityTitleBiblio>? EnumerableTitleBiblio { get; init; }
            = new HashSet<EntityTitleBiblio>();

        public IEnumerable<EntityBiblioImage>? EnumerableBiblioImage { get; init; }
            = new HashSet<EntityBiblioImage>();

        public IEnumerable<EntityBiblioLecture>? EnumerableBiblioLecture { get; init; }
            = new HashSet<EntityBiblioLecture>();

        #endregion

        #endregion
    }
}
