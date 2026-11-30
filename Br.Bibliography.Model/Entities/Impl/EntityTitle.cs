using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Title;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityTitle : Entity<EntityTitle>, IEntityTitleFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyEdition { get; set; }

        public int? KeyPublisher { get; set; }

        public int? KeyLanguage { get; set; }

        public int? KeyYear { get; set; }

        public int? KeyDisclaimer { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityEdition? EntityEdition { get; }

        public EntityPublisher? EntityPublisher { get; }

        public EntityLanguage? EntityLanguage { get; }

        public EntityYear? EntityYear { get; }

        public EntityDisclaimer? EntityDisclaimer { get; }

        #endregion

        #region Associations

        public IEnumerable<EntityTitleUrl>? EnumerableTitleUrl { get; init; }
            = new HashSet<EntityTitleUrl>();

        public IEnumerable<EntityTitleBiblio>? EnumerableTitleBiblio { get; init; }
            = new HashSet<EntityTitleBiblio>();


        #endregion

        #endregion
    }
}
