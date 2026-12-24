using ORFTPUpload.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORFTPUpload.BusinessClass
{
    class Parse_data_txt_group_zero
    {
        public static List<MFMetadata> returnCurrenDataTxt(string textFile)
        {
            List<MFMetadata> groupZeroDataTxt = new List<MFMetadata>();
            List<string> errorDocumentNumber = new List<string>();
            try
            {

                using (StreamReader data = File.OpenText(textFile))
                {
                    // var filetext =data.ReadLine();

                    string s = string.Empty;

                    var tempDocumentNumber = string.Empty;

                    while ((s = data.ReadLine()) != null)
                    {
                        string[] Linedata = s.Split('|');

                        if (s.Count(x => x == '|') >= 5)
                        {
                            tempDocumentNumber = s;

                            groupZeroDataTxt.Add(new MFMetadata
                            {
                                DocumentNumber = Linedata[0].ToString(),
                                RecordingDate_Time = Convert.ToDateTime(Linedata[1].ToString()),
                                PageNum = Convert.ToInt32(Linedata[2].ToString()),
                                DocumentType = Linedata[3].ToString(),
                                BookPage = Linedata[4].ToString(),
                                //RecordingDate = Convert.ToDateTime(Linedata[5].ToString().Split('\\')[1].Replace("\\", "")),
                                RecordingDate = Convert.ToDateTime(Linedata[5].ToString().Split('\\')[1].Replace("\\", "")),
                                FileName = Linedata[5].ToString().Split('\\')[2].Replace("\\", ""),
                                uploadby = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToLower().Replace("public\\", ""),
                                uploadTime = DateTime.Now

                            });

                        }

                        else
                        {
                            if (!errorDocumentNumber.Contains(tempDocumentNumber))
                            {
                                errorDocumentNumber.Add(tempDocumentNumber);
                            }
                        }
                    }
                }

                if (errorDocumentNumber.Count > 0)
                {
                    string erorNumbers = string.Empty;

                    foreach (var str in errorDocumentNumber)
                    {
                        erorNumbers += str + System.Environment.NewLine;
                    }

                    File.WriteAllText(textFile.Replace(".txt", "_errorDocumentNumbers_"+DateTime.Now.ToString()+".txt"), erorNumbers);

                }


                return groupZeroDataTxt;

                
            }

            catch (Exception ex)
            {

                return null;
            }
        }
    }
}
