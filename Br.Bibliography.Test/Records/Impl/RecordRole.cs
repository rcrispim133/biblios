using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Interfaces;

namespace Br.Bibliography.Test.Records.Impl
{
    public class RecordRole : IRecordRole
    {
        #region CONSTRUCTOR

        private RecordRole() { }

        #endregion

        #region FACTORY

        public static IRecordRole CreateRecord() => new RecordRole();

        #endregion

        public EntityRole? EntityDefault => throw new NotImplementedException();

        public EntityRole? EntityBaseNull => throw new NotImplementedException();

        public EntityRole? EntityBaseZeroKey => throw new NotImplementedException();

        public EntityRole? EntityBaseMinKey => throw new NotImplementedException();

        public EntityRole? EntityBaseMaxKey => throw new NotImplementedException();

        public EntityRole? EntityBaseRandomKey => throw new NotImplementedException();

        public EntityRole? EntityTextNull => throw new NotImplementedException();

        public EntityRole? EntityTextEmpty => throw new NotImplementedException();

        public EntityRole? EntityTextWhitespace => throw new NotImplementedException();

        public EntityRole? EntityTextBlank => throw new NotImplementedException();

        public EntityRole? EntityTextDefault => throw new NotImplementedException();

        public EntityRole? EntityTextOverflow => throw new NotImplementedException();

        public EntityRole? EntityTextRandom => throw new NotImplementedException();

        public EntityRole? EnumerableDefault => throw new NotImplementedException();

        public EntityRole? EnumerableEmpty => throw new NotImplementedException();

        public EntityRole? EnumerableNull => throw new NotImplementedException();
    }
}
