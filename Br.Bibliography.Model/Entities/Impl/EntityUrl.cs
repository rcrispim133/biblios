using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Url;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityUrl : Entity<EntityUrl>, IEntityUrlFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityTitleUrl>? EnumerableTitleUrl { get; init; }
            = new HashSet<EntityTitleUrl>();

        #endregion

        #endregion
    }
}
