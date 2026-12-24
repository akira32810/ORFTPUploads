namespace ORFTPUpload
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LogData")]
    public partial class LogData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogID { get; set; }

        [StringLength(255)]
        public string CurUser { get; set; }
        
        [StringLength(10)]
        public string LogType { get; set; }

        public string ErrorMessage { get; set; }

        public DateTime dateRecorded { get; set; }

        public LogData()
        {
            dateRecorded = DateTime.Now;
        }
    }
}
