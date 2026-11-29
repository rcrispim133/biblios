namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityPublisher
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyCity { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityCity? EntityCity { get; set; }

        #endregion

        #region Associations

        public IEnumerable<EntityTitle>? EnumerableTitle { get; init; }
            = new HashSet<EntityTitle>();

        #endregion

        #endregion
    }
}
