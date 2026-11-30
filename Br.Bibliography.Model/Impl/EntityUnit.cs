using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Unit;

namespace Br.Bibliography.Model.Impl
{
    public class EntityUnit : Entity<EntityUnit>, IEntityUnitFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        public string? Acronym { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityCourse>? EnumerableCourse { get; init; }
            = new HashSet<EntityCourse>();

        #endregion

        #endregion
    }
}
