namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityState
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyCountry { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityCountry? EntityCountry { get; set; }

        #endregion

        #region Associations

        public IEnumerable<EntityCity>? EnumerableCity { get; init; }
            = new HashSet<EntityCity>();

        #endregion

        #endregion
    }
}
