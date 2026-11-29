namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityPre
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
