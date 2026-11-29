using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Test.Records.Base;
using Br.Bibliography.Util.Extensions.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Base;
using System.Net;

namespace Br.Bibliography.Test.Units.Base
{
    public abstract class Unit<TEntity, TPacket, TRecord, TController> :
        IUnit<TEntity, TPacket, TRecord, TController>
        where TEntity : class, IEntity<TEntity>
        where TPacket : IPacket<TEntity>
        where TRecord : IRecord<TEntity, TPacket>
        where TController : IController<TEntity, TPacket>
    {
        #region CONSTRUCTOR

        protected Unit(TController controller, TRecord record)
        {
            Controller = controller;
            Record = record;
        }

        #endregion

        #region PROPERTIES

        public virtual TController Controller { get; init; }

        public virtual TRecord Record { get; init; }

        #endregion

        #region ERROR

        [TestMethod]
        public virtual void ErrorCreateEntityBaseNull()
        {
            // Arrange
            var record = Record.EntityBaseNull;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNull(packet?.Entity);
            Assert.IsNotNull(packet);
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.BadRequest.ParseFromEnum(), $"HttpStatusCode: {packet.HttpStatusCode}");
        }

        [TestMethod]
        public virtual void ErrorCreateEntityTextNull()
        {
            // Arrange
            var record = Record.EntityTextNull;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNull(packet?.Entity);
            Assert.IsNotNull(packet);
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.BadRequest.ParseFromEnum());
        }

        #endregion

        #region BASE

        [TestMethod]
        public virtual void SuccessCreateEntityBaseDefault()
        {
            // Arrange
            var record = Record.EntityDefault;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        [TestMethod]
        public virtual void SuccessCreateEntityBaseMaxKey()
        {
            // Arrange
            var record = Record.EntityBaseMaxKey;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        [TestMethod]
        public virtual void SuccessCreateEntityBaseMinKey()
        {
            // Arrange
            var record = Record.EntityBaseMinKey;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        [TestMethod]
        public virtual void SuccessCreateEntityBaseRandomKey()
        {
            // Arrange
            var record = Record.EntityBaseRandomKey;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        [TestMethod]
        public virtual void SuccessCreateEntityBaseZeroKey()
        {
            // Arrange
            var record = Record.EntityBaseZeroKey;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        #endregion

        #region TEXT

        [TestMethod]
        public virtual void SuccessCreateEntityTextBlank()
        {
            // Arrange
            var record = Record.EntityTextBlank;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        [TestMethod]
        public virtual void SuccessCreateEntityTextDefault()
        {
            // Arrange
            var record = Record.EntityTextDefault;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        [TestMethod]
        public virtual void SuccessCreateEntityTextEmpty()
        {
            // Arrange
            var record = Record.EntityTextEmpty;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        [TestMethod]
        public virtual void SuccessCreateEntityTextOverflow()
        {
            // Arrange
            var record = Record.EntityTextOverflow;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        [TestMethod]
        public virtual void SuccessCreateEntityTextRandom()
        {
            // Arrange
            var record = Record.EntityTextRandom;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.IsNotNull(packet);
            Assert.IsNotNull(packet.Entity);
            Assert.IsTrue(packet.Entity.Equals(record)); // TODO: Overhead Entity
            Assert.IsTrue(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        #endregion
    }
}
