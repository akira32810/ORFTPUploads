using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ORFTPUpload.Model;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using DataFormat = RestSharp.DataFormat;

namespace ORFTPUpload.BusinessClass
{

    /*to test content class with HCP
     * 
     
         
         */
    //documentation HCP: \\fileserver.public.example.com\share\Install\Hitachi Content Platform\Documentation
    class CopyToHCP_RestFul
    {


        const string HCPRestPath = "https://microfilm.public.example.com/rest/";
      //  const string HCPRestPath = "https://microfilm.public.example.com/rest/Testing/";
        public static string FullDestDir = string.Empty;
        public static List<MFMetadata> parseDataGroup_zero;
        public static List<DtypeNames> typeList = new List<DtypeNames>();

        public static async Task<bool> RestFulDataCopyHCP(string SourceFilepath, string DestinationFilepath, TextBlock percentage, ProgressBar pbar)
        {
            StringBuilder sbErrorFile = new StringBuilder();
            try
            {
                int count = 0;

                parseDataGroup_zero = Parse_data_txt_group_zero.returnCurrenDataTxt(SourceFilepath + "\\data.txt");

                //get document type fullname

                JArray dtypeNames = JArray.Parse(Properties.Resources.DTypes);

                foreach (var item in dtypeNames)
                {
                    typeList.Add(new DtypeNames
                    {
                        SNDTypes = item["SNDTypes"].ToString(),
                        FNDTypes = item["FNDTypes"].ToString()

                    });
                }


                await Application.Current.Dispatcher.Invoke(async () =>
                {
                    //var datetimeNow = DateTime.Now.ToString("yyyyMMddTHHmmss");
                    // FullDestDir = HCPRestPath + DestinationFilepath + "_" + datetimeNow;
                    FullDestDir = HCPRestPath + DestinationFilepath;


                    DirectoryInfo D = new DirectoryInfo(SourceFilepath);
                    FileInfo[] Files = D.GetFiles();
                    var totalFiles = D.GetFiles().Count();

                    percentage.Text = "Copying to HCP:  0/" + totalFiles + "(0 %)";
                    pbar.Visibility = Visibility.Visible;
                    pbar.Value = 0;
                    pbar.Maximum = totalFiles;
                    int count_complete = 0;
   
                    foreach (FileInfo file in Files)
                    {
                        try
                        {
                            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;


                            if (!checkIfFileExists(FullDestDir + "/" + file.Name))
                            {

                                var uploadBy = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToLower().Replace("public\\", "");
                                var client = new RestClient(FullDestDir + "/" + file.Name);

                                RestRequest request = new RestRequest(Method.PUT);

                                request.AddHeader("Authorization", System.Configuration.ConfigurationManager.AppSettings["HcpAuthorization"]);


                                request.AddParameter("content", File.ReadAllBytes(SourceFilepath + "\\" + file.Name), ParameterType.RequestBody);

                                var response = await client.ExecuteTaskAsync(request);


                                if (response.StatusCode.ToString() != "Created")
                                {
                                    //retry to create file here? wait 8 seconds
                                    System.Threading.Thread.Sleep(8000);

                                    var retryUpload = await RetryUploadFileAndAddMetaData(SourceFilepath + "\\" + file.Name, FullDestDir + "/" + file.Name);

                                    bool successUpload = retryUpload.Item1;
                                    string RetryErrorUploadstr = retryUpload.Item2;

                                    if (!successUpload)
                                    {

                                        count++;

                                        sbErrorFile.AppendLine(SourceFilepath + "\\" + file.Name + " | error: " + RetryErrorUploadstr);
                                        //this will loop too many email
                                        //logFile.logErrorHCP(RetryErrorUploadstr);
                                    }

                                }

                                else if (response.StatusCode.ToString() == "Created")
                                {
                                    bool isMedataComplete = await isAddMetaDataToFileComplete(FullDestDir + "/" + file.Name, file.Name);
                                    if (isMedataComplete)
                                    {
                                        count_complete++;
                                        //    percentage.Text = Cop
                                        var percentage_completed = (float)(count_complete / (float)totalFiles) * 100;
                                        percentage.Text = "Copying to HCP:  " + count_complete + "/" + totalFiles + " - " + percentage_completed + " %";
                                        pbar.Value = count_complete;
                                    }

                                }

                            }

                            else
                            {
                                bool isFileWithMetadata = await isFilehaveMetadata(FullDestDir + "/" + file.Name);
                                if (!isFileWithMetadata) //if it doesn't have meta data, add it.
                                {
                                    percentage.Text = "Adding metadata for current file...";
                                    bool isMedataComplete = await isAddMetaDataToFileComplete(FullDestDir + "/" + file.Name, file.Name);
                                    if (isMedataComplete)
                                    {
                                        count_complete++;
                                        var percentage_completed = (float)(count_complete / (float)totalFiles) * 100;
                                        percentage.Text = "Copying to HCP:  " + count_complete + "/" + totalFiles + " - " + percentage_completed + " %";
                                        pbar.Value = count_complete;
                                    }
                                }
                                else
                                {
                                    count_complete++;
                                    var percentage_completed = (float)(count_complete / (float)totalFiles) * 100;
                                    percentage.Text = "Copying to HCP:  " + count_complete + "/" + totalFiles + " - " + percentage_completed + " %";
                                    pbar.Value = count_complete;
                                }
                            }

                        }

                        catch (Exception e)
                        {
                            //retrying on catch
                            //retry to create file here? wait 8 seconds
                            System.Threading.Thread.Sleep(8000);

                            var retryUpload = await RetryUploadFileAndAddMetaData(SourceFilepath + "\\" + file.Name, FullDestDir + "/" + file.Name);

                            bool successUpload = retryUpload.Item1;
                            string RetryErrorUploadstr = retryUpload.Item2;

                            if (!successUpload)
                            {
                                count++;
                                sbErrorFile.AppendLine(SourceFilepath + "\\" + file.Name + " | error: " + e.Message);
                                //this might loop too many email
                             //   logFile.logErrorHCP(RetryErrorUploadstr);
                            }
                       
               
                        }


                    }

                    percentage.Text = "Copy to HCP completed!";
                    //return true;


                });


                if (count > 0)
                {
                    logFile.logErrorHCP(sbErrorFile.ToString());
                    return false;
                }
                else
                {
                    return true;
                }

            }


            catch (Exception e)
            {
               
                logFile.logErrorHCP(e.Message + System.Environment.NewLine + sbErrorFile.ToString());
                return false;
            }


        }

        private static async Task<(bool, string)> RetryUploadFileAndAddMetaData(string CurrentErrorFilePath, string DestinationFilePath)
        {

            bool SuccessUpload = false;
            string Error = string.Empty;
            var client = new RestClient(DestinationFilePath);

            RestRequest request = new RestRequest(Method.PUT);

            request.AddHeader("Authorization", System.Configuration.ConfigurationManager.AppSettings["HcpAuthorization"]);


            request.AddParameter("content", File.ReadAllBytes(CurrentErrorFilePath), ParameterType.RequestBody);

            var response = await client.ExecuteTaskAsync(request);

            if (response.StatusCode.ToString() == "Created")
            {
                // return false;
                SuccessUpload = true;
            }

            else
            {
                Error = "File Error on file: "+CurrentErrorFilePath+ " | ErrorMsg = "+response.ErrorMessage + " | ErrorException  = " + response.ErrorException + " | Status code = (File exist possibly)" + response.StatusCode;
            }

            return (SuccessUpload, Error);
               // return true;


        }

        private static bool checkIfFileExists(string URLPath)
        {
            // HttpWebResponse response = null;
            // var request = (HttpWebRequest)WebRequest.Create(URLPath);

            var client = new RestClient(URLPath);
            RestRequest request = new RestRequest(Method.HEAD);

            request.AddHeader("Authorization", System.Configuration.ConfigurationManager.AppSettings["HcpAuthorization"]);

            var response = client.Execute(request);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                return false;
            }

            else
                return true;

        }


        public static async Task<bool> isFilehaveMetadata(string fileURI)
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            var client = new RestClient(fileURI);
            RestRequest request = new RestRequest(Method.GET);

            request.AddHeader("Authorization", System.Configuration.ConfigurationManager.AppSettings["HcpAuthorization"]);

            request.AddParameter("type", "custom-metadata-info", ParameterType.QueryString);

            var response = await client.ExecuteTaskAsync(request);
            // var response = client.Execute(request);

            if (!string.IsNullOrEmpty(response.Content))
                return true;

            else
                return false;


        }

        private async static Task<bool> isAddMetaDataToFileComplete(string ExistingFile, string currentFilename)
        {
            if (checkIfFileExists(ExistingFile))
            {
                //var uploadBy = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToLower().Replace("public\\", "");
                //var time = DateTime.Now;
                var client = new RestClient(ExistingFile);

                RestRequest request = new RestRequest(Method.PUT);

                request.AddHeader("Authorization", System.Configuration.ConfigurationManager.AppSettings["HcpAuthorization"]);

       
                request.RequestFormat = DataFormat.Xml;
                request.AddHeader("Content-Type", "multipart/form-data");

                request.AddParameter("type", "custom-metadata", ParameterType.QueryString);
                request.AddParameter("annotation", "MFMetadata", ParameterType.QueryString);

                //string json = JsonConvert.SerializeObject(mfdata);

                //search and find the matching filename and then add to MFmetadata if found from parseDataGroup_zero global variable

                var currentData = parseDataGroup_zero.Where(x => x.FileName == currentFilename).FirstOrDefault();
                 //name from type

                if (currentData != null)
                {
         

                    currentData.DocumentTypeFullName = typeList.Where(x => x.SNDTypes == currentData.DocumentType).Select(x => x.FNDTypes).FirstOrDefault();

                   //currentData.Grantor = new List<string>(new string[] {
                   //    "Allan",
                   //    "Bob"
                   // });

                   // currentData.Grantee = new List<string>(new string[]
                   // {
                   //     "Hellen",
                   //     "John"
                   // });
                    
                    //currentData.Grantor.Add("Allan");
                    //currentData.Grantor.Add("Bob");

                    //currentData.Grantee.Add("Hellen");
                    //currentData.Grantee.Add("John");



                    string json = JsonConvert.SerializeObject(currentData);
                    XNode node = JsonConvert.DeserializeXNode(json, "Root");
                    request.AddParameter("application/xml", node, ParameterType.RequestBody);

                }


                //XNode node = JsonConvert.DeserializeXNode(json, "Root");

              //  request.AddParameter("application/xml", node, ParameterType.RequestBody);
                var response = await client.ExecuteTaskAsync(request);



                return true;

            }

            else
                return false;

        }



      

        #region not being use in this program
        //xml to json, input xml request, report back json result format. use this to query on web
        public static string displayAnnotationForObject(string filePath)
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            var client = new RestClient(filePath);

        

            //request.AddHeader("Content-Type", "application/xml");

            string fileName = "20190010872.tif";
            string pageNum = "2";
            string recordingDate = "2019-01-09";
            //string xml = Properties.Resources.HCPSearchRecordingDateXMl;
            string xmlSearch = string.Empty;
            string test = string.Empty;


            DateTime startDate = new DateTime(2019, 1, 7);
            DateTime endDate = new DateTime(2019, 1, 9);

            for (DateTime date = startDate; date.Date <= endDate.Date; date = date.AddDays(1))
            {
                RestRequest request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", System.Configuration.ConfigurationManager.AppSettings["HcpAuthorization"]);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Accept", "application/json");

                string xml = Properties.Resources.HCPSearchRecordingDateXMl;
                xmlSearch = xml.Replace("{RecordingDate}", date.Date.ToString("yyyy-MM-dd"));
                request.AddParameter("application/xml", xmlSearch, ParameterType.RequestBody);
                var response = client.Execute(request);
                test += response.Content;          
            }
            

            // string json = @"{ 'Foo': '"+fileName+"' }";

            // JObject rss = JObject.Parse(json);

            //var postTitles =
            //    from p in rss["channel"]["item"]
            //    select (string)p["title"];

            //string json = JsonConvert.SerializeObject(queryIT);

            //request.AddParameter("type", "custom-metadata", ParameterType.QueryString);
            //   request.AddParameter("annotation", "MFMetadata", ParameterType.QueryString);

            //  var rawlxml = @"X:\RPT323\tempxml\test.xml";
            //StringBuilder sb = new StringBuilder();
            //var data = File.ReadAllLines(rawlxml);

            //foreach (var line in data)
            //{
            //    sb.AppendLine(line);
            //}

            //request.AddParameter("application/xml", queryIT, ParameterType.RequestBody);

            //request.AddParameter("application/xml", xmlSearch, ParameterType.RequestBody);





            return test;
        }


        public static string CreateContentClassHCP()
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            var client = new RestClient("https://microfilm.public.example.com/mapi/tenants/");
            RestRequest request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", System.Configuration.ConfigurationManager.AppSettings["HcpAuthorization"]);
            request.AddHeader("Content-Type", "application/xml");
            request.AddHeader("Accept", "application/json");
            string xml = Properties.Resources.CreateContentClass;

            request.AddParameter("application/xml", xml, ParameterType.RequestBody);
             var response = client.Execute(request);

            return response.Content;


        }

        #endregion
    }
}
