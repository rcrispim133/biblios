namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityBiblioAuthor
    {
        #region Keys

        public int? Key { get; set; }

        public int? KeyBiblio { get; set; }

        public int? KeyAuthor { get; set; }

        #endregion

        #region Impl

        #region Compositions

        public EntityBiblio? EntityBiblio { get; set; }

        public EntityAuthor? EntityAuthor { get; set; }

        #endregion

        #endregion
    }
}
