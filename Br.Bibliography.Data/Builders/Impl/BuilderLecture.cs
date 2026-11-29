using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;


namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderLecture : Base.Builder
    {
        #region Constructor

        private BuilderLecture() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderLecture();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.LECTURE];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityLecture>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Key

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key)
                .HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts))
                .IsUnique();

            e.HasIndex(x => x.KeyCredit)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.LECTURE, Constant.Entity.CREDIT ]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyWork)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.LECTURE, Constant.Entity.WORK]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyEffort)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.LECTURE, Constant.Entity.EFFORT]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyEffort)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.LECTURE, Constant.Entity.TYPE]))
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

            e.Property(x => x.KeyCredit)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.CREDIT]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyWork)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.WORK]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyEffort)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.EFFORT]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyType)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.TYPE]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Acronym)
                .HasColumnName(Fluent.AcronymColumnNameFromParams(EntityNameParts))
                .HasMaxLength(Constant.Max.Desc)
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Text)
                .HasColumnName(Fluent.TextColumnNameFromParams(EntityNameParts))
                .HasMaxLength(Constant.Max.Text)
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Translate)
                .HasColumnName(Fluent.TextColumnNameFromParams([Constant.Properties.TRANSLATE, Constant.Entity.LECTURE ]))
                .HasMaxLength(Constant.Max.Text)
                .HasColumnOrder(order++)
                .IsRequired(false);

            e.Property(x => x.Activation)
                .HasColumnName(Fluent.DateTimeColumnNameFromParams([ Constant.Properties.ACTIVATION, Constant.Entity.LECTURE ]))
                .HasColumnOrder(order++)
                .IsRequired(false);

            e.Property(x => x.Deactivation)
                .HasColumnName(Fluent.DateTimeColumnNameFromParams([Constant.Properties.DEACTIVATION, Constant.Entity.LECTURE]))
                .HasColumnOrder(order++)
                .IsRequired(false);

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityCredit)
                .WithMany(x => x.EnumerableLecture)
                .HasForeignKey(x => x.KeyCredit)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.CREDIT ]));

            e.HasOne(x => x.EntityWork)
                .WithMany(x => x.EnumerableLecture)
                .HasForeignKey(x => x.KeyWork)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.WORK ]));

            e.HasOne(x => x.EntityEffort)
                .WithMany(x => x.EnumerableLecture)
                .HasForeignKey(x => x.KeyEffort)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.EFFORT ]));

            e.HasOne(x => x.EntityType)
                .WithMany(x => x.EnumerableLecture)
                .HasForeignKey(x => x.KeyType)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.TYPE ]));

            e.HasMany(x => x.EnumerableBiblioLecture)
                .WithOne(x => x.EntityLecture)
                .HasForeignKey(x => x.KeyLecture)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.BIBLIO, Constant.Entity.LECTURE ]));

            e.HasMany(x => x.EnumerableSection)
                .WithOne(x => x.EntityLecture)
                .HasForeignKey(x => x.KeyLecture)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.SECTION ]));

            e.HasMany(x => x.EnumerableLectureTeacher)
                .WithOne(x => x.EntityLecture)
                .HasForeignKey(x => x.KeyLecture)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.TEACHER, Constant.Entity.LECTURE ]));

            e.HasMany(x => x.EnumerableLectureCourse)
                .WithOne(x => x.EntityLecture)
                .HasForeignKey(x => x.KeyLecture)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.LECTURE, Constant.Entity.COURSE ]));

            e.HasMany(x => x.EnumerableLecturePre)
                .WithOne(x => x.EntityLecture)
                .HasForeignKey(x => x.KeyLecture)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([ Constant.Entity.LECTURE, Constant.Entity.LECTURE , Constant.Entity.PRE ]));

            #endregion
        }
    }
}
