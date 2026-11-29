using Br.Bibliography.Testing.Records.Base;
using Br.Bibliography.Util.Extensions.Impl;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Base;
using System.Net;

namespace Br.Bibliography.Testing.Units.Base
{
    public abstract class Unit<TEntity, TPacket, TRecord, TController> :
        IUnit<TEntity, TPacket, TRecord, TController>
        where TEntity : class
        where TPacket : IPacket<TEntity>
        where TRecord : IRecord<TEntity, TPacket>
        where TController : IController<TEntity, TPacket>
    {
        public abstract TController Controller { get; init; }

        public abstract TRecord Record { get; init; }

        protected Unit(TController controller) => Controller = controller;

        public virtual void ErrorCreateEntityBaseNull()
        {
            // Arrange
            var record = Record.EntityBaseNull;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.Null(packet?.Payload);
            Assert.NotNull(packet);
            Assert.True(packet.HttpStatusCode == HttpStatusCode.BadRequest.ParseFromEnum());
        }

        public virtual void ErrorCreateEntityTextNull()
        {
            // Arrange
            var record = Record.EntityTextNull;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.Null(packet?.Payload);
            Assert.NotNull(packet);
            Assert.True(packet.HttpStatusCode == HttpStatusCode.BadRequest.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityBaseDefault()
        {
            // Arrange
            var record = Record.EntityDefault;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityBaseMaxKey()
        {
            // Arrange
            var record = Record.EntityBaseMaxKey;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityBaseMinKey()
        {
            // Arrange
            var record = Record.EntityBaseMinKey;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityBaseRandomKey()
        {
            // Arrange
            var record = Record.EntityBaseRandomKey;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityBaseZeroKey()
        {
            // Arrange
            var record = Record.EntityBaseZeroKey;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityTextBlank()
        {
            // Arrange
            var record = Record.EntityTextBlank;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityTextDefault()
        {
            // Arrange
            var record = Record.EntityTextDefault;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityTextEmpty()
        {
            // Arrange
            var record = Record.EntityTextEmpty;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityTextOverflow()
        {
            // Arrange
            var record = Record.EntityTextOverflow;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }

        public virtual void SuccessCreateEntityTextRandom()
        {
            // Arrange
            var record = Record.EntityTextRandom;

            // Act
            var packet = Controller.HandleCreate(record);

            // Assert
            Assert.NotNull(packet);
            Assert.NotNull(packet.Payload);
            Assert.True(packet.Payload.Equals(record)); // TODO: Overhead Entity
            Assert.True(packet.HttpStatusCode == HttpStatusCode.OK.ParseFromEnum());
        }
    }
}
