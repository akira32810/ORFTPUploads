using Newtonsoft.Json.Linq;
using ORFTPUpload.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ORFTPUpload.BusinessClass
{
    class ParsePFA
    {

        
        public static void ParseTxtFile(string InputPathOfFile, string OutPutFile)
        {
            try
            {

                List<string> errorDocumentNumber = new List<string>();
                List<PFAProperties> pfaEntries = new List<PFAProperties>();

                string DatePFA = Convert.ToDateTime(File.ReadLines(InputPathOfFile).First().Split('|')[1].ToString()).ToShortDateString();

                //   return File.ReadLines(PathOfFile).First();
                using (StreamReader sr = File.OpenText(InputPathOfFile))
                {
                    string s = string.Empty;

                    var tempDocumentNumber = string.Empty;

                    

               
                    while ((s = sr.ReadLine()) != null)
                    {

                        string[] LineData = s.Split('|');
                        //  MessageBox.Show(s.Count(x => x == '|').ToString());

                        //   if (s.Count(x => x == '|') >= 9)
                        if (s.Count(x => x == '|') >= 9)
                        {
                            tempDocumentNumber = s;

                            pfaEntries.Add(new PFAProperties
                            {

                                DocumentNumber = LineData[0].ToString(),
                                RecordingDate = LineData[1].ToString(),
                                DocumentType = LineData[3].ToString(),
                                Grantor = LineData[5].Split(',').ToList(),
                                GrantorCorp = LineData[6].Split(',').ToList(),
                                Grantee = LineData[7].Split(',').ToList(),
                                GranteeCorp = LineData[8].Split(',').ToList()
                            });

                        }

                        else
                        {
                            if (!errorDocumentNumber.Contains(tempDocumentNumber))
                            {
                                errorDocumentNumber.Add(tempDocumentNumber);
                            }
                        }

                        
                     //   File.AppendAllText("C:\\temp\\testdata.txt", s);
                        //do your thing here...

                    }

                }

                if (errorDocumentNumber.Count>0)
                {
                    string erorNumbers = string.Empty;

                    foreach(var str in errorDocumentNumber)
                    {
                        erorNumbers += str + System.Environment.NewLine;
                    }

                    File.WriteAllText(InputPathOfFile.Replace(".txt","_errorDocumentNumbers.txt"), erorNumbers);

                }


               // StringBuilder sb = new StringBuilder();

                List<DtypeNames> typeList = new List<DtypeNames>();
                JArray dtypeNames = JArray.Parse(Properties.Resources.DTypes);

                foreach (var item in dtypeNames)
                {
                    typeList.Add(new DtypeNames
                    {
                        SNDTypes = item["SNDTypes"].ToString(),
                        FNDTypes = item["FNDTypes"].ToString()

                    });
                }


                using (StreamWriter sw = new StreamWriter(OutPutFile))
                {
                    sw.WriteLine("00000000000, "+DatePFA+", x, x, Control Control, , ");
                    foreach (var item in pfaEntries)
                    {
                        var DocumentTypeFullName = typeList.Where(x => x.SNDTypes == item.DocumentType).Select(x => x.FNDTypes).FirstOrDefault();

                        foreach (var nameStr in item.Grantor)
                        {
                            if (!string.IsNullOrEmpty(nameStr))
                            {
                                //sb.AppendLine(item.DocumentNumber + ", " + item.RecordingDate + ", " + DocumentTypeFullName + ", Grantor, " + nameStr + ", , ");
                                sw.WriteLine(item.DocumentNumber + ", " + item.RecordingDate + ", " + DocumentTypeFullName + ", Grantor, " + nameStr + ", , ");
                            }
                        }

                        foreach (var nameStr in item.GrantorCorp)
                        {
                            if (!string.IsNullOrEmpty(nameStr))
                            {
                                // sb.AppendLine(item.DocumentNumber + ", " + item.RecordingDate + ", " + DocumentTypeFullName + ", GrantorCorp, " + nameStr + ", , ");
                                sw.WriteLine(item.DocumentNumber + ", " + item.RecordingDate + ", " + DocumentTypeFullName + ", Grantor, " + nameStr + ", , ");
                            }
                        }

                        foreach (var nameStr in item.Grantee)
                        {
                            if (!string.IsNullOrEmpty(nameStr))
                            {
                                // sb.AppendLine(item.DocumentNumber + ", " + item.RecordingDate + ", " + DocumentTypeFullName + ", Grantee, " + nameStr + ", , ");
                                sw.WriteLine(item.DocumentNumber + ", " + item.RecordingDate + ", " + DocumentTypeFullName + ", Grantee, " + nameStr + ", , ");
                            }
                        }


                        foreach (var nameStr in item.GranteeCorp)
                        {
                            if (!string.IsNullOrEmpty(nameStr))
                            {
                                // sb.AppendLine(item.DocumentNumber + ", " + item.RecordingDate + ", " + DocumentTypeFullName + ", GranteeCorp, " + nameStr + ", , ");
                                sw.WriteLine(item.DocumentNumber + ", " + item.RecordingDate + ", " + DocumentTypeFullName + ", Grantee, " + nameStr + ", , ");
                            }
                        }


                    }

                }
                //write to text file

             //   File.WriteAllText(OutPutFile, sb.ToString());


            }
            catch(Exception ex)
            {
             //   MessageBox.Show(ex.Message);
            }
//            return pfaEntries;

        }


        


    }
}
