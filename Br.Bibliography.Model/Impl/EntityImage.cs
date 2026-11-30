using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Interfaces.Image;

namespace Br.Bibliography.Model.Impl
{
    public class EntityImage : Entity<EntityImage>, IEntityImageFacade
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
