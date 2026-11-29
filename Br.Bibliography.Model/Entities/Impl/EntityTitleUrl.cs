namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityTitleUrl
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyTitle { get; set; }

        public int? KeyUrl { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityTitle? EntityTitle { get; set; }

        public EntityUrl? EntityUrl { get; set; }

        #endregion

        #endregion
    }
}
