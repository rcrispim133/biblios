using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Interfaces;

namespace Br.Bibliography.Test.Records.Impl
{
    public class RecordUser : IRecordUser
    {
        #region CONSTRUCTOR

        private RecordUser() { }

        #endregion

        #region FACTORY

        public static IRecordUser CreateRecord() => new RecordUser();

        #endregion

        public EntityUser? EntityDefault => throw new NotImplementedException();

        public EntityUser? EntityBaseNull => throw new NotImplementedException();

        public EntityUser? EntityBaseZeroKey => throw new NotImplementedException();

        public EntityUser? EntityBaseMinKey => throw new NotImplementedException();

        public EntityUser? EntityBaseMaxKey => throw new NotImplementedException();

        public EntityUser? EntityBaseRandomKey => throw new NotImplementedException();

        public EntityUser? EntityTextNull => throw new NotImplementedException();

        public EntityUser? EntityTextEmpty => throw new NotImplementedException();

        public EntityUser? EntityTextWhitespace => throw new NotImplementedException();

        public EntityUser? EntityTextBlank => throw new NotImplementedException();

        public EntityUser? EntityTextDefault => throw new NotImplementedException();

        public EntityUser? EntityTextOverflow => throw new NotImplementedException();

        public EntityUser? EntityTextRandom => throw new NotImplementedException();

        public EntityUser? EnumerableDefault => throw new NotImplementedException();

        public EntityUser? EnumerableEmpty => throw new NotImplementedException();

        public EntityUser? EnumerableNull => throw new NotImplementedException();
    }
}
