using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Interfaces;

namespace Br.Bibliography.Test.Records.Impl
{
    public class RecordUserClaim : IRecordUserClaim
    {
        #region CONSTRUCTOR

        private RecordUserClaim() { }

        #endregion

        #region FACTORY

        public static IRecordUserClaim CreateRecord() => new RecordUserClaim();

        #endregion

        public EntityUserClaim? EntityDefault => throw new NotImplementedException();

        public EntityUserClaim? EntityBaseNull => throw new NotImplementedException();

        public EntityUserClaim? EntityBaseZeroKey => throw new NotImplementedException();

        public EntityUserClaim? EntityBaseMinKey => throw new NotImplementedException();

        public EntityUserClaim? EntityBaseMaxKey => throw new NotImplementedException();

        public EntityUserClaim? EntityBaseRandomKey => throw new NotImplementedException();

        public EntityUserClaim? EntityTextNull => throw new NotImplementedException();

        public EntityUserClaim? EntityTextEmpty => throw new NotImplementedException();

        public EntityUserClaim? EntityTextWhitespace => throw new NotImplementedException();

        public EntityUserClaim? EntityTextBlank => throw new NotImplementedException();

        public EntityUserClaim? EntityTextDefault => throw new NotImplementedException();

        public EntityUserClaim? EntityTextOverflow => throw new NotImplementedException();

        public EntityUserClaim? EntityTextRandom => throw new NotImplementedException();

        public EntityUserClaim? EnumerableDefault => throw new NotImplementedException();

        public EntityUserClaim? EnumerableEmpty => throw new NotImplementedException();

        public EntityUserClaim? EnumerableNull => throw new NotImplementedException();
    }
}
