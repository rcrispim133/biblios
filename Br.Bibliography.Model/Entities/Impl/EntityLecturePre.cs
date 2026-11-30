using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.LecturePre;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityLecturePre : Entity<EntityLecturePre>, IEntityLecturePreFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyLecture { get; set; }

        public int? KeyPre { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityLecture? EntityLecture { get; set; }

        public EntityPre? EntityPre { get; set; }

        #endregion

        #endregion
    }
}
