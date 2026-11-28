using Br.Bibliography.Model.Entities.Base.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Identity;
using System.Text.Json.Serialization;

namespace Br.Bibliography.Model.Entities.Interfaces.Identity
{
    public interface IEntityUserRole : IEntityBase<EntityUserRole>
    {
        #region Impl

        #region Compositions

        [JsonIgnore]
        EntityUser? EntityUser { get; set; }

        [JsonIgnore]
        EntityRole? EntityRole { get; set; }

        #endregion

        #endregion

        #region Scaffold

        #region Compositions

        [JsonIgnore]
        IEntityUser? IEntityUser { get; }

        [JsonIgnore]
        IEntityRole? IEntityRole { get; }

        #endregion

        #endregion
    }
}
