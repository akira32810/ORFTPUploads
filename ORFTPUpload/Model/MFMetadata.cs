using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORFTPUpload.Model
{
    class MFMetadata
    {
        public string DocumentNumber { get; set; }

        public DateTime RecordingDate_Time { get; set; }

        public int PageNum { get; set; }

        public string DocumentType { get; set; }

        public string DocumentTypeFullName { get; set; }

        //public List<string> Grantor { get; set; }

        //public List<string> Grantee { get; set; }

        //public List<string> GrantorCorp { get; set; }

        //public List<string> GranteeCorp { get; set; }


        public string BookPage { get; set; }
      
        public DateTime RecordingDate { get; set; }
        public string FileName { get; set; }


        public string uploadby { get; set; }



     
        public DateTime uploadTime { get; set; }
        
    }
}
