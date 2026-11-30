using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Interfaces;

namespace Br.Bibliography.Test.Records.Impl
{
    public class RecordUserRole : IRecordUserRole
    {
        #region CONSTRUCTOR

        private RecordUserRole() { }

        #endregion

        #region FACTORY

        public static IRecordUserRole CreateRecord() => new RecordUserRole();

        #endregion

        public EntityUserRole? EntityDefault => throw new NotImplementedException();

        public EntityUserRole? EntityBaseNull => throw new NotImplementedException();

        public EntityUserRole? EntityBaseZeroKey => throw new NotImplementedException();

        public EntityUserRole? EntityBaseMinKey => throw new NotImplementedException();

        public EntityUserRole? EntityBaseMaxKey => throw new NotImplementedException();

        public EntityUserRole? EntityBaseRandomKey => throw new NotImplementedException();

        public EntityUserRole? EntityTextNull => throw new NotImplementedException();

        public EntityUserRole? EntityTextEmpty => throw new NotImplementedException();

        public EntityUserRole? EntityTextWhitespace => throw new NotImplementedException();

        public EntityUserRole? EntityTextBlank => throw new NotImplementedException();

        public EntityUserRole? EntityTextDefault => throw new NotImplementedException();

        public EntityUserRole? EntityTextOverflow => throw new NotImplementedException();

        public EntityUserRole? EntityTextRandom => throw new NotImplementedException();

        public EntityUserRole? EnumerableDefault => throw new NotImplementedException();

        public EntityUserRole? EnumerableEmpty => throw new NotImplementedException();

        public EntityUserRole? EnumerableNull => throw new NotImplementedException();
    }
}
