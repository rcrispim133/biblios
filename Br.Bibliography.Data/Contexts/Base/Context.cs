using Br.Bibliography.Model.Entities.Impl.Alumni;
using Br.Bibliography.Model.Entities.Impl.Biblio;
using Br.Bibliography.Model.Entities.Impl.Duo;
using Br.Bibliography.Model.Entities.Impl.Entitled;
using Br.Bibliography.Model.Entities.Impl.Identity;
using Br.Bibliography.Model.Entities.Impl.Locals;
using Br.Bibliography.Model.Entities.Impl.Sector;
using Br.Bibliography.Model.Entities.Impl.Series;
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
        #region Alumni

        public DbSet<EntityCredit> DbSetCredit { get; set; }

        public DbSet<EntityEffort> DbSetEffort { get; set; }

        public DbSet<EntityLecture> DbSetLecture { get; set; }

        public DbSet<EntityPre> DbSetPre { get; set; }

        public DbSet<EntityTeacher> DbSetTeacher { get; set; }

        public DbSet<EntityType> DbSetType { get; set; }

        public DbSet<EntityWork> DbSetWork { get; set; }

        #endregion

        #region Biblio

        public DbSet<EntityAuthor> DbSetAuthor { get; set; }

        public DbSet<EntityBiblio> DbSetBiblio { get; set; }

        public DbSet<EntityImage> DbSetImage { get; set; }

        #endregion

        #region Duo

        public DbSet<EntityBiblioAuthor> DbSetBiblioAuthor { get; set; }

        public DbSet<EntityBiblioImage> DbSetBiblioImage { get; set; }

        public DbSet<EntityBiblioLecture> DbSetBiblioLecture { get; set; }

        public DbSet<EntityLectureCourse> DbSetLectureCourse { get; set; }

        public DbSet<EntityLecturePre> DbSetLecturePre { get; set; }

        public DbSet<EntityLectureTeacher> DbSetLectureTeacher { get; set; }

        public DbSet<EntityTitleBiblio> DbSetTitleBiblio { get; set; }

        public DbSet<EntityTitleUrl> DbSetTitleUrl { get; set; }

        #endregion

        #region Entitled

        public DbSet<EntityDisclaimer> DbSetDisclaimer { get; set; }

        public DbSet<EntityEdition> DbSetEdition { get; set; }

        public DbSet<EntityLanguage> DbSetLanguage { get; set; }

        public DbSet<EntityPublisher> DbSetPublisher { get; set; }

        public DbSet<EntityTitle> DbSetTitle { get; set; }

        public DbSet<EntityUrl> DbSetUrl { get; set; }

        public DbSet<EntityYear> DbSetYear { get; set; }

        #endregion

        #region Identity

        public DbSet<EntityRole> DbSetRole => Roles;

        public DbSet<EntityUser> DbSetUser => Users;

        public DbSet<EntityUserClaim> DbSetUserClaim => UserClaims;

        public DbSet<EntityUserRole> DbSetUserRole => UserRoles;

        #endregion

        #region Locals

        public DbSet<EntityCity> DbSetCity { get; set; }

        public DbSet<EntityCountry> DbSetCountry { get; set; }

        public DbSet<EntityState> DbSetState { get; set; }

        #endregion

        #region Sector

        public DbSet<EntityDetail> DbSetDetail { get; set; }

        public DbSet<EntityLine> DbSetLine { get; set; }

        public DbSet<EntitySection> DbSetSection { get; set; }

        #endregion

        #region Series

        public DbSet<EntityCourse> DbSetCourse { get; set; }

        public DbSet<EntityCycle> DbSetCycle { get; set; }

        public DbSet<EntityDuration> DbSetDuration { get; set; }

        public DbSet<EntityPeriod> DbSetPeriod { get; set; }

        public DbSet<EntityUnit> DbSetUnit { get; set; }


        #endregion
    }
}
