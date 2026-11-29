namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityDetail
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntitySection>? EnumerableSection { get; init; }
            = new HashSet<EntitySection>();

        #endregion

        #endregion
    }
}
