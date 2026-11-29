namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityTitleBiblio
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyTitle { get; set; }

        public int? KeyBiblio { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityTitle? EntityTitle { get; set; }

        public EntityBiblio? EntityBiblio { get; set; }

        #endregion

        #endregion
    }
}
