using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderCity : Base.Builder
    {
        #region Constructor

        private BuilderCity() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderCity();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.CITY];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityCity>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.KeyState)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.CITY, Constant.Entity.STATE]))
                .IsUnique(false);

            #endregion

            #region Order

            var order = Constant.Math.Zero;

            #endregion

            #region Properties

            e.Property(x => x.Key)
                .HasColumnName(Fluent.KeyColumnNameFromParams(EntityNameParts))
                .HasColumnOrder(order++)
                .UseAutoincrement()
                .IsRequired();

            e.Property(x => x.KeyState)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.STATE]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Text)
                .HasColumnName(Fluent.TextColumnNameFromParams(EntityNameParts))
                .HasMaxLength(Constant.Max.Text)
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityState)
                .WithMany(x => x.EnumerableCity)
                .HasForeignKey(x => x.KeyState)
                .HasPrincipalKey(x=> x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.CITY, Constant.Entity.STATE]));

            e.HasMany(x => x.EnumerablePublisher)
                .WithOne(x => x.EntityCity)
                .HasForeignKey(x => x.KeyCity)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.CITY, Constant.Entity.PUBLISHER]));

            #endregion
        }
    }
}
