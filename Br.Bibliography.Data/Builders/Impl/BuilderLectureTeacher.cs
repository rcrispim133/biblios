using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderLectureTeacher : Base.Builder
    {
        #region Constructor

        private BuilderLectureTeacher() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderLectureTeacher();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.LECTURE, Constant.Entity.TEACHER];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityLectureTeacher>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.KeyLecture)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.LECTURE, Constant.Entity.TEACHER, Constant.Entity.LECTURE]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyTeacher)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.LECTURE, Constant.Entity.TEACHER, Constant.Entity.TEACHER]))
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

            e.Property(x => x.KeyLecture)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.LECTURE]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyTeacher)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.TEACHER]))
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityLecture)
                .WithMany(x => x.EnumerableLectureTeacher)
                .HasForeignKey(x => x.KeyLecture)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.LECTURE, Constant.Entity.TEACHER, Constant.Entity.LECTURE]));

            e.HasOne(x => x.EntityTeacher)
                .WithMany(x => x.EnumerableLectureTeacher)
                .HasForeignKey(x => x.KeyTeacher)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.LECTURE, Constant.Entity.TEACHER, Constant.Entity.TEACHER]));

            #endregion
        }
    }
}
