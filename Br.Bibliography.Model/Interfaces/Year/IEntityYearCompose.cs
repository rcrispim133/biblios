using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Year
{
    public interface IEntityYearCompose : IEntityCompose
    {
        int? KeyYear { get; set; }

        EntityYear? EntityYear { get; set; }
    }
}
