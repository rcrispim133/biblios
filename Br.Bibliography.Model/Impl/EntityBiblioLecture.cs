using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.BiblioLecture;

namespace Br.Bibliography.Model.Impl
{
    public class EntityBiblioLecture : Entity<EntityBiblioLecture>, IEntityBiblioLectureFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyBiblio { get; set; }

        public int? KeyLecture { get; set; }

        #endregion

        #region Impl

        #region Composition

        public EntityBiblio? EntityBiblio { get; set; }

        public EntityLecture? EntityLecture { get; set; }

        #endregion

        #endregion
    }
}
