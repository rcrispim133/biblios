using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Base;
using Br.Bibliography.Web.Packets.Interfaces;

namespace Br.Bibliography.Test.Records.Interfaces
{
    public interface IRecordUserLogin : IRecord<EntityUserLogin, IPacketUserLogin>
    {
    }
}
