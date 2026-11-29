using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderTitleUrl : Base.Builder
    {
        #region Constructor

        private BuilderTitleUrl() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderTitleUrl();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.TITLE, Constant.Entity.URL];

        #endregion
        
        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityTitleUrl>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.KeyTitle)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.TITLE, Constant.Entity.URL, Constant.Entity.TITLE]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyUrl)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.TITLE, Constant.Entity.URL, Constant.Entity.URL]))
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

            e.Property(x => x.KeyTitle)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.TITLE]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyUrl)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.URL]))
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityTitle)
                .WithMany(x => x.EnumerableTitleUrl)
                .HasForeignKey(x => x.KeyTitle)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.URL, Constant.Entity.TITLE]));

            e.HasOne(x => x.EntityUrl)
                .WithMany(x => x.EnumerableTitleUrl)
                .HasForeignKey(x => x.KeyUrl)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.TITLE, Constant.Entity.URL, Constant.Entity.URL]));

            #endregion
        }
    }
}
