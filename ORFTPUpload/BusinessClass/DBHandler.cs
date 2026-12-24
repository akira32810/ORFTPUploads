using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORFTPUpload.BusinessClass
{
     class DBHandler
    {

        LogContext db = new LogContext();
         public void AddLog(string user, string errorMessage, string LogType)
        {
          
            LogData newLog = new LogData();
            newLog.CurUser = user;
            newLog.LogType = LogType;
            newLog.ErrorMessage = errorMessage;
            db.LogDatas.Add(newLog);
            db.SaveChanges();
        }

        public List<string> LogDisplay(string filter)
        {
            try
            {
                List<string> logdata = new List<string>();

                var mylog = db.LogDatas.ToList();

                if (filter == "ftp")
                {
                    mylog = db.LogDatas.Where(x => x.LogType.ToLower().Contains("ftp")).ToList();
                }

                if (filter =="hcp")
                {
                    mylog = db.LogDatas.Where(x => x.LogType.ToLower().Contains("hcp")).ToList();
                }
                


                foreach (var log in mylog)
                {
                    logdata.Add("Error: " + log.ErrorMessage + ".  User (" + log.CurUser + ") - " + log.dateRecorded + " - type:  "+log.LogType);

                }

                return logdata;

            }

            catch { return null;  }
        }


    }
}
