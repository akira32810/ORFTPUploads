using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ORFTPUpload.Model
{
    class PFAProperties
    {

        public string DocumentNumber { get; set; }

        public string RecordingDate { get; set; }

        public string DocumentType { get; set; }

       // public string NameType { get; set; }

        public List<string> Grantor { get; set; }

        public List<string> GrantorCorp { get; set; }

        public List<string> Grantee { get; set; }

        public List<string> GranteeCorp { get; set; }



    }
}
