using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;


namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderBiblioImage : Base.Builder
    {
        #region Constructor

        private BuilderBiblioImage() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderBiblioImage();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.BIBLIO, Constant.Entity.IMAGE];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityBiblioImage>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.KeyBiblio)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.BIBLIO, Constant.Entity.IMAGE, Constant.Entity.BIBLIO]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyImage)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.BIBLIO, Constant.Entity.IMAGE, Constant.Entity.IMAGE]))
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

            e.Property(x => x.KeyBiblio)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.BIBLIO]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyImage)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.IMAGE]))
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityBiblio)
                .WithMany(x => x.EnumerableBiblioImage)
                .HasForeignKey(x => x.KeyBiblio)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.BIBLIO, Constant.Entity.IMAGE, Constant.Entity.BIBLIO]));

            e.HasOne(x => x.EntityImage)
                .WithMany(x => x.EnumerableBiblioImage)
                .HasForeignKey(x => x.KeyBiblio)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.BIBLIO, Constant.Entity.IMAGE, Constant.Entity.IMAGE]));

            #endregion
        }
    }
}
