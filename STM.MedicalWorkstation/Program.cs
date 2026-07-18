using FellowOakDicom;
using FellowOakDicom.Imaging;
using Leadtools.Dicom;
using Serilog;
using STM.MedicalWorkstation.Connection.AuthSDK;
using STM.MedicalWorkstation.Infrastructure.Services.Auth;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Configuration;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM.MedicalWorkstation
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Support.SetLicense();
#if LEADTOOLS_V175_OR_LATER
            Support.SetLicense();
#else
            //Support.Unlock(false);
#endif
            DicomEngine.Startup();
            try
            {
                bool bConfigure = ReadCommandLine(args);
                if (bConfigure)
                    return;
            }
            catch { }

            Log.Logger = new LoggerConfiguration()
               .MinimumLevel.Debug()
               .WriteTo.File("logs\\app-.log", rollingInterval: RollingInterval.Day)
               .CreateLogger();


        
            try
            {
                Log.Information("Ứng dụng khởi động");
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

                // Giao diện tối toàn cục (Visual Studio Dark) — cấu hình tập trung tại AppTheme
                Presentation.Theme.AppTheme.Apply();

               


                new DicomSetupBuilder()
                    .RegisterServices(s => s
                        .AddFellowOakDicom()
                        .AddImageManager<ImageSharpImageManager>())
                    .Build();
                var stopwatch = new System.Diagnostics.Stopwatch();
                stopwatch.Start();

                LoadOrrthanc();
                System.Windows.Forms.Application.Run(new AppContextWithAuth());
                stopwatch.Stop();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Ứng dụng bị lỗi");
            }
            finally
            {
                Log.CloseAndFlush();
            }

            DicomEngine.Shutdown();
        }

        private static void LoadOrrthanc()
        {
            
            ServiceLocator.Initialize();
        }

        static bool ReadCommandLine(string[] args)
        {
            return false;
        }
    }
}
