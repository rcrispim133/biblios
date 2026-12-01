using Br.Bibliography.Model.Impl;
using Br.Bibliography.Test.Records.Interfaces;
using Br.Bibliography.Util.Constants.Base;

namespace Br.Bibliography.Test.Records.Impl
{
    public class RecordCountry : IRecordCountry
    {
        #region CONSTRUCTOR

        private RecordCountry() { }

        #endregion

        #region FACTORY

        public static IRecordCountry CreateRecord() => new RecordCountry();

        #endregion

        #region BASE

        public EntityCountry? EntityDefault =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableState = []
            };

        public EntityCountry? EntityBaseNull => null;

        public EntityCountry? EntityBaseZeroKey =>
            new()
            {
                Key = Constant.Math.Zero,
                Text = Constant.String.EMPTY,
                EnumerableState = []
            };

        public EntityCountry? EntityBaseMinKey =>
            new()
            {
                Key = Constant.Math.Minimum,
                Text = Constant.String.EMPTY,
                EnumerableState = []
            };

        public EntityCountry? EntityBaseMaxKey =>
            new()
            {
                Key = Constant.Math.Maximum,
                Text = Constant.String.EMPTY,
                EnumerableState = []
            };

        public EntityCountry? EntityBaseRandomKey =>
            new()
            {
                Key = Constant.Math.Random,
                Text = Constant.String.EMPTY,
                EnumerableState = []
            };

        #endregion

        #region TEXT

        public EntityCountry? EntityTextNull =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.NULL,
                EnumerableState = []
            };

        public EntityCountry? EntityTextEmpty =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableState = []
            };

        public EntityCountry? EntityTextWhitespace =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.WHITESPACE,
                EnumerableState = []
            };

        public EntityCountry? EntityTextRandom =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.RANDOM,
                EnumerableState = []
            };

        public EntityCountry? EnumerableDefault =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableState = default!
            };

        public EntityCountry? EnumerableEmpty =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableState = []
            };

        public EntityCountry? EnumerableNull =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableState = []
            };

        public EntityCountry? EntityTextBlank =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.BLANK,
                EnumerableState = []
            };

        public EntityCountry? EntityTextDefault =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.DEFAULT,
                EnumerableState = []
            };

        public EntityCountry? EntityTextOverflow =>
            new()
            {
                Key = Constant.Default.Key,
                Text = new string(Constant.Char.EMPTY, Constant.Max.Text + 1),
                EnumerableState = []
            };

        #endregion
    }
}
