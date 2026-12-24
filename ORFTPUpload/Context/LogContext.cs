namespace ORFTPUpload
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class LogContext : DbContext
    {
        public LogContext()
            : base("name=LogContext")
        {
            
        }

        public virtual DbSet<LogData> LogDatas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LogData>()
                .Property(e => e.CurUser)
                .IsUnicode(false);

            modelBuilder.Entity<LogData>()
                .Property(e => e.ErrorMessage)
                .IsUnicode(false);
        }
    }
}
