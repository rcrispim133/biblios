using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Data.Builders.Impl;
using Br.Bibliography.Model.Entities.Impl.Alumni;
using Br.Bibliography.Model.Entities.Impl.Biblio;
using Br.Bibliography.Model.Entities.Impl.Duo;
using Br.Bibliography.Model.Entities.Impl.Entitled;
using Br.Bibliography.Model.Entities.Impl.Identity;
using Br.Bibliography.Model.Entities.Impl.Locals;
using Br.Bibliography.Model.Entities.Impl.Sector;
using Br.Bibliography.Model.Entities.Impl.Series;
using Br.Bibliography.Util.Constants.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using EntityState = Br.Bibliography.Model.Entities.Impl.Locals.EntityState;

namespace Br.Bibliography.Data.Contexts.Base
{
    public abstract class Context<TEntity> : IContext<TEntity> where TEntity : class
    {
        #region Context

        public abstract DbSet<TEntity> DbSet { get; init; }

        public abstract DatabaseFacade Database { get; init; }

        public abstract Func<int> SaveChanges { get; init; }

        #endregion
    }

    public class Context : IdentityDbContext<
        EntityUser,
        EntityRole,
        int,
        EntityUserClaim,
        EntityUserRole,
        IdentityUserLogin<int>,
        IdentityRoleClaim<int>,
        IdentityUserToken<int>,
        IdentityUserPasskey<int>>
    {
        public DbSet<EntityAuthor> DbSetAuthor { get; set; }
        public DbSet<EntityBiblio> DbSetBiblio { get; set; }
        public DbSet<EntityBiblioAuthor> DbSetBiblioAuthor { get; set; }
        public DbSet<EntityBiblioImage> DbSetBiblioImage { get; set; }
        public DbSet<EntityBiblioLecture> DbSetBiblioLecture { get; set; }
        public DbSet<EntityCity> DbSetCity { get; set; }
        public DbSet<EntityCountry> DbSetCountry { get; set; }
        public DbSet<EntityCourse> DbSetCourse { get; set; }
        public DbSet<EntityCredit> DbSetCredit { get; set; }
        public DbSet<EntityCycle> DbSetCycle { get; set; }
        public DbSet<EntityDetail> DbSetDetail { get; set; }
        public DbSet<EntityDisclaimer> DbSetDisclaimer { get; set; }
        public DbSet<EntityDuration> DbSetDuration { get; set; }
        public DbSet<EntityEdition> DbSetEdition { get; set; }
        public DbSet<EntityEffort> DbSetEffort { get; set; }
        public DbSet<EntityImage> DbSetImage { get; set; }
        public DbSet<EntityLanguage> DbSetLanguage { get; set; }
        public DbSet<EntityLecture> DbSetLecture { get; set; }
        public DbSet<EntityLectureCourse> DbSetLectureCourse { get; set; }
        public DbSet<EntityLecturePre> DbSetLecturePre { get; set; }
        public DbSet<EntityLectureTeacher> DbSetLectureTeacher { get; set; }
        public DbSet<EntityLine> DbSetLine { get; set; }
        public DbSet<EntityPeriod> DbSetPeriod { get; set; }
        public DbSet<EntityPre> DbSetPre { get; set; }
        public DbSet<EntityPublisher> DbSetPublisher { get; set; }
        public DbSet<EntityRole> DbSetRole => Roles;
        public DbSet<EntitySection> DbSetSection { get; set; }
        public DbSet<EntityState> DbSetState { get; set; }
        public DbSet<EntityTeacher> DbSetTeacher { get; set; }
        public DbSet<EntityTitle> DbSetTitle { get; set; }
        public DbSet<EntityTitleBiblio> DbSetTitleBiblio { get; set; }
        public DbSet<EntityTitleUrl> DbSetTitleUrl { get; set; }
        public DbSet<EntityType> DbSetType { get; set; }
        public DbSet<EntityUnit> DbSetUnit { get; set; }
        public DbSet<EntityUrl> DbSetUrl { get; set; }
        public DbSet<EntityUser> DbSetUser => Users;
        public DbSet<EntityUserClaim> DbSetUserClaim => UserClaims;
        public DbSet<EntityUserRole> DbSetUserRole => UserRoles;
        public DbSet<EntityWork> DbSetWork { get; set; }
        public DbSet<EntityYear> DbSetYear { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string basePath = Path.GetFullPath(Constant.Default.RelativePathDatabaseName);
            if (!Directory.Exists(basePath)) Directory.CreateDirectory(basePath);
            string filePath = $"{basePath}/{Constant.Default.DatabaseName}";
            string connectionString = $"Data Source={filePath}";
            optionsBuilder.UseSqlite(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            IBuilder[] modelers = [
                    new BuilderAuthor(),
                    new BuilderBiblio(),
                    new BuilderBiblioAuthor(),
                    new BuilderBiblioImage(),
                    new BuilderBiblioLecture(),
                    new BuilderCity(),
                    new BuilderCountry(),
                    new BuilderCourse(),
                    new BuilderCredit(),
                    new BuilderCycle(),
                    new BuilderDetail(),
                    new BuilderDetail(),
                    new BuilderDisclaimer(),
                    new BuilderDuration(),
                    new BuilderEdition(),
                    new BuilderEffort(),
                    new BuilderImage(),
                    new BuilderLanguage(),
                    new BuilderLecture(),
                    new BuilderLectureCourse(),
                    new BuilderLecturePre(),
                    new BuilderLectureTeacher(),
                    new BuilderLine(),
                    new BuilderPeriod(),
                    new BuilderPre(),
                    new BuilderPublisher(),
                    new BuilderRole(),
                    new BuilderSection(),
                    new BuilderState(),
                    new BuilderTeacher(),
                    new BuilderTitle(),
                    new BuilderTitleBiblio(),
                    new BuilderTitleUrl(),
                    new BuilderType(),
                    new BuilderUnit(),
                    new BuilderUrl(),
                    new BuilderUser(),
                    new BuilderUserClaim(),
                    new BuilderUserRole(),
                    new BuilderWork(),
                    new BuilderYear()
                ];

            foreach (var modeler in modelers)
                modeler.Build(builder);
        }
    }
}