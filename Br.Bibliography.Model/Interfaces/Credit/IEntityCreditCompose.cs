using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Credit
{
    public interface IEntityCreditCompose : IEntityCompose
    {
        int? KeyCredit { get; set; }

        EntityCredit? EntityCredit { get; set; }
    }
}
