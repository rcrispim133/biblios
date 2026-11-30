using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.LecturePre;

namespace Br.Bibliography.Model.Impl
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
