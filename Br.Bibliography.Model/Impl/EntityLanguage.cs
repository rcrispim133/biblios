using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Language;

namespace Br.Bibliography.Model.Impl
{
    public class EntityLanguage : Entity<EntityLanguage>, IEntityLanguageFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Association

        public IEnumerable<EntityTitle>? EnumerableTitle { get; init; }
            = new HashSet<EntityTitle>();

        #endregion

        #endregion
    }
}
