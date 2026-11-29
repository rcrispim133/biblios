using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Testing.Records.Base;
using Br.Bibliography.Testing.Records.Interfaces;
using Br.Bibliography.Web.Packets.Impl.Locals;

namespace Br.Bibliography.Testing.Records.Impl
{
    public class RecordCountry : Record<EntityCountry, PacketCountry>, IRecordCountry
    {
        public override EntityCountry? EntityBaseDefault { get; init; }
        public override EntityCountry? EntityBaseNull { get; init; }
        public override EntityCountry? EntityBaseZeroKey { get; init; }
        public override EntityCountry? EntityBaseMinKey { get; init; }
        public override EntityCountry? EntityBaseMaxKey { get; init; }
        public override EntityCountry? EntityBaseRandomKey { get; init; }
        public override EntityCountry? EntityTextNull { get; init; }
        public override EntityCountry? EntityTextEmpty { get; init; }
        public override EntityCountry? EntityTextWhitespace { get; init; }
        public override EntityCountry? EntityTextRandom { get; init; }
    }
}
