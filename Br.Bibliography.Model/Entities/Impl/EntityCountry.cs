namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityCountry
    {
        #region Keys

        public int? Key { get; set; }

        #endregion


        #region Properties

        public string? Text { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityState>? EnumerableStates { get; init; }
            = new HashSet<EntityState>();

        #endregion

        #endregion
    }
}
