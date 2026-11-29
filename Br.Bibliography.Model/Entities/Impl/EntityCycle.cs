using System.Text.Json.Serialization;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityCycle
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityCourse>? EnumerableCourse { get; init; }
            = new HashSet<EntityCourse>();

        #endregion

        #endregion
    }
}
