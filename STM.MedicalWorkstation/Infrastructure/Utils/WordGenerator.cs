//using DocumentFormat.OpenXml.Packaging;
//using STM.MedicalWorkstation.Domain.Entities;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace STM.MedicalWorkstation.Infrastructure.Utils
//{
//    public class WordGenerator
//    {
//        public static void GenerateWordFromTemplate(string templatePath, string outputPath, ConclusionResult _result)
//        {
//            //Copy sang file word mới tránh lỗi bị thay đổi wordtemplate
//            File.Copy(templatePath, outputPath, true);

//            // Mở Word chỉnh sửa
//            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(outputPath, true))
//            {
//                string docText = null;
//                using (StreamReader sr = new StreamReader(wordDoc.MainDocumentPart.GetStream()))
//                {
//                    docText = sr.ReadToEnd();
//                }

//                // Replace file word
//                docText = docText.Replace("{PatientID}", _result.PatientName);
//                docText = docText.Replace("{PatientName}", _result.PatientName);
//                docText = docText.Replace("{PatientDate}", _result.PatientName);
//                docText = docText.Replace("{PatientGender}", _result.PatientName);
//                docText = docText.Replace("{PatientAdrress}", _result.PatientName);

//                docText = docText.Replace("{RadiologyDepartment}", _result.PatientName);
//                docText = docText.Replace("{PhysicanIndication}", _result.PhysicanIndication);
//                docText = docText.Replace("{Radiologist}", _result.Radiologist);
//                //docText = docText.Replace("{PhysicanIndication}", _result.PhysicanIndication);
//                docText = docText.Replace("{ClinicalDiagnosis}", _result.ClinicalDiagnosis);
//                docText = docText.Replace("{DeviveName}", _result.Device);
//                docText = docText.Replace("{RadioGrapher}", _result.RadioGrapher);
//                docText = docText.Replace("{ImagingServiceCode}", _result.Service);

//                docText = docText.Replace("{DiagnoseInfo}", _result.Description);
//                docText = docText.Replace("{DiagnoseResult}", _result.Result);
//                docText = docText.Replace("{_day}", DateTime.Now.Day.ToString());
//                docText = docText.Replace("{_month}", DateTime.Now.Month.ToString());
//                docText = docText.Replace("{_year}", DateTime.Now.Year.ToString());
//                docText = docText.Replace("{_radiologyPhysician}", _result.Radiologist);

//                using (StreamWriter sw = new StreamWriter(wordDoc.MainDocumentPart.GetStream(FileMode.Create)))
//                {
//                    sw.Write(docText);
//                }
//            }
//        }
//    }
//}
