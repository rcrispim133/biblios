using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces.Lecture;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityLecture : Entity<EntityLecture>, IEntityLectureFacade
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyCredit { get; set; }

        public int? KeyWork { get; set; }

        public int? KeyEffort { get; set; }

        public int? KeyType { get; set; }

        #endregion

        #region Properties

        public string? Acronym { get; set; }

        public string? Text { get; set; }

        public string? Translate { get; set; }

        public DateTime? Activation { get; set; }

        public DateTime? Deactivation { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityCredit? EntityCredit { get; set; }

        public EntityWork? EntityWork { get; set; }

        public EntityEffort? EntityEffort { get; set; }

        public EntityType? EntityType { get; set; }

        #endregion

        #region Associations

        public IEnumerable<EntitySection>? EnumerableSection { get; init; }
            = new HashSet<EntitySection>();

        public IEnumerable<EntityBiblioLecture>? EnumerableBiblioLecture { get; init; }
            = new HashSet<EntityBiblioLecture>();

        public IEnumerable<EntityLecturePre>? EnumerableLecturePre { get; init; }
            = new HashSet<EntityLecturePre>();

        public IEnumerable<EntityLectureCourse>? EnumerableLectureCourse { get; init; }
            = new HashSet<EntityLectureCourse>();

        public IEnumerable<EntityLectureTeacher>? EnumerableLectureTeacher { get; init; }
            = new HashSet<EntityLectureTeacher>();

        #endregion

        #endregion
    }
}
