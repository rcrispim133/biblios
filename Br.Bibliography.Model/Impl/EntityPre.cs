using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Pre;

namespace Br.Bibliography.Model.Impl
{
    public class EntityPre : Entity<EntityPre>, IEntityPreFacade
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityLecturePre>? EnumerableLecturePre { get; init; }
            = new HashSet<EntityLecturePre>();

        #endregion

        #endregion
    }
}
