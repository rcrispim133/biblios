using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Interfaces;

namespace Br.Bibliography.Model.Entities.Impl
{
    public class EntityImage : Entity<EntityImage>, IEntityImage
    {
        #region Keys

        public int? Key { get; set; }

        #endregion

        #region Properties

        public string? Text { get; set; }

        public byte[]? Raw { get; set; }

        #endregion

        #region Impl

        #region Associations

        public IEnumerable<EntityBiblioImage>? EnumerableBiblioImage { get; init; }
            = new HashSet<EntityBiblioImage>();

        #endregion

        #endregion
    }
}
