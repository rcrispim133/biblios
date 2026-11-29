using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntitySection : Entity<EntitySection>, IEntitySection
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyDetail { get; set; }

        public int? KeyLecture { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityDetail? EntityDetail { get; set; }

        public EntityLecture? EntityLecture { get; set; }

        #endregion

        #region Associations

        public IEnumerable<EntityLine>? EnumerableLine { get; init; }
            = new HashSet<EntityLine>();

        #endregion

        #endregion
    }
}
