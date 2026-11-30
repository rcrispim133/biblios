using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Line;

namespace Br.Bibliography.Model.Impl
{
    public class EntityLine : Entity<EntityLine>, IEntityLineFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeySection { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        public string? LineMark { get; set; }

        public int? LineOrder { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntitySection? EntitySection { get; set; }

        #endregion

        #endregion
    }
}
