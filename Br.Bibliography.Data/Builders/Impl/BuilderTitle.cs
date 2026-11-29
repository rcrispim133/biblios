using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderTitle : Base.Builder
    {
        #region Constructor

        private BuilderTitle() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderTitle();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.TITLE];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityTitle>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.KeyEdition)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.TITLE, Constant.Entity.EDITION]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyPublisher)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.TITLE, Constant.Entity.PUBLISHER]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyLanguage)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.TITLE, Constant.Entity.LANGUAGE]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyYear)
               .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                   [Constant.Entity.TITLE, Constant.Entity.YEAR]))
               .IsUnique(false);

            e.HasIndex(x => x.KeyDisclaimer)
               .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                   [Constant.Entity.TITLE, Constant.Entity.DISCLAIMER]))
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

            e.Property(x => x.Text)
                .HasColumnName(Fluent.TextColumnNameFromParams(EntityNameParts))
                .HasMaxLength(Constant.Max.Text)
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityEdition)
                .WithMany(x => x.EnumerableTitle)
                .HasForeignKey(x => x.KeyEdition)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.EDITION]));

            e.HasOne(x => x.EntityPublisher)
                .WithMany(x => x.EnumerableTitle)
                .HasForeignKey(x => x.KeyPublisher)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.PUBLISHER]));

            e.HasOne(x => x.EntityLanguage)
                .WithMany(x => x.EnumerableTitle)
                .HasForeignKey(x => x.KeyLanguage)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.LANGUAGE]));

            e.HasOne(x => x.EntityYear)
                .WithMany(x => x.EnumerableTitle)
                .HasForeignKey(x => x.KeyYear)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.YEAR]));

            e.HasOne(x => x.EntityDisclaimer)
                .WithMany(x => x.EnumerableTitle)
                .HasForeignKey(x => x.KeyDisclaimer)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.DISCLAIMER]));

            e.HasMany(x => x.EnumerableTitleUrl)
                .WithOne(x => x.EntityTitle)
                .HasForeignKey(x => x.KeyTitle)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.TITLE, Constant.Entity.URL]));

            e.HasMany(x => x.EnumerableTitleBiblio)
                .WithOne(x => x.EntityTitle)
                .HasForeignKey(x => x.KeyTitle)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.TITLE, Constant.Entity.BIBLIO]));

            #endregion
        }
    }
}
