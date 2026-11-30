using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Author;

namespace Br.Bibliography.Model.Impl
{
    public class EntityAuthor : Entity<EntityAuthor>, IEntityAuthorFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Acronym { get; set; }

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Association

        public IEnumerable<EntityBiblioAuthor>? EnumerableBiblioAuthor { get; init; }
            = new HashSet<EntityBiblioAuthor>();

        #endregion

        #endregion
    }
}
