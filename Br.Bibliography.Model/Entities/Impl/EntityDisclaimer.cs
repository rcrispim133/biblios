using System.Text.Json.Serialization;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityDisclaimer
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Desc { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityTitle>? EnumerableTitle { get; init; }
            = new HashSet<EntityTitle>();

        #endregion

        #endregion
    }
}
