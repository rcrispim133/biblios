using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderBiblioAuthor : Base.Builder
    {
        #region Constructor

        private BuilderBiblioAuthor() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderBiblioAuthor();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.BIBLIO, Constant.Entity.AUTHOR];
        
        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityBiblioAuthor>();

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
                    [ Constant.Entity.BIBLIO, Constant.Entity.AUTHOR, Constant.Entity.BIBLIO]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyAuthor)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.BIBLIO, Constant.Entity.AUTHOR, Constant.Entity.AUTHOR]))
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
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([ Constant.Entity.BIBLIO ]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyAuthor)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.AUTHOR]))
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityBiblio)
                .WithMany(x => x.EnumerableBiblioAuthor)
                .HasForeignKey(x => x.KeyBiblio)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.BIBLIO, Constant.Entity.AUTHOR, Constant.Entity.BIBLIO]));

            e.HasOne(x => x.EntityAuthor)
                .WithMany(x => x.EnumerableBiblioAuthor)
                .HasForeignKey(x => x.KeyAuthor)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.BIBLIO, Constant.Entity.AUTHOR, Constant.Entity.AUTHOR]));
            
            #endregion
        }
    }
}
