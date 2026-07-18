using FellowOakDicom.Network;
using FellowOakDicom.Network.Client;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Infrastructure.Utils
{
    public static class DicomEcho
    {
        public static async Task<(bool Success, string Message)> RunEchoAsync(
            string localAe,
            string remoteAe,
            string remoteIp,
            int remotePort,
            int timeoutMs = 5000)
        {
            Log.Information($"Bắt đầu C-ECHO: localAE={localAe}, remoteAE={remoteAe}, ip={remoteIp}, port={remotePort}");

            try
            {
                // Pre-check TCP
                if (!await IsTcpOpenAsync(remoteIp, remotePort, 2000))
                {
                    string msg = $"Không kết nối được {remoteIp}:{remotePort}. Port có thể đang đóng hoặc firewall chặn.";
                    Log.Warning(msg);
                    return (false, msg);
                }

                var cts = new CancellationTokenSource(millisecondsDelay: timeoutMs);

                var client = DicomClientFactory.Create(remoteIp, remotePort, false, localAe, remoteAe);

                DicomCEchoResponse response = null;
                var echo = new DicomCEchoRequest();
                echo.OnResponseReceived += (req, resp) => response = resp;

                await client.AddRequestAsync(echo);
                await client.SendAsync(cts.Token);

                if (response == null)
                {
                    Log.Warning($"Không nhận được phản hồi C-ECHO.");
                    return (false, "Không nhận được phản hồi C-ECHO.");
                }
                else if (response.Status == DicomStatus.Success)
                {
                    Log.Information($"C-ECHO thành công (Status=Success).");
                    return (true, "Kết nối DICOM thành công (C-ECHO OK).");
                }
                else
                {
                    string msg = $"Máy in trả về lỗi: {response.Status}";
                    Log.Warning(msg);
                    return (false, msg);
                }
            }
            catch (SocketException sex)
            {
                Log.Error($"SocketException: " + sex.Message);
                return (false, $"Lỗi socket: {sex.Message}");
            }
            catch (DicomAssociationRejectedException rex)
            {
                Log.Error($"AssociationRejected: " + rex.Message);
                return (false, $"Association bị từ chối: {rex.Message}");
            }
            catch (OperationCanceledException)
            {
                Log.Error($"Timeout khi gửi C-ECHO.");
                return (false, "Hết thời gian chờ khi gửi C-ECHO.");
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                return (false, $"Lỗi không xác định: {ex.Message}");
            }
        }

        private static async Task<bool> IsTcpOpenAsync(string host, int port, int timeoutMs)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var task = client.ConnectAsync(host, port);
                    var result = await Task.WhenAny(task, Task.Delay(timeoutMs));
                    return task.IsCompleted && client.Connected;
                }
            }
            catch
            {
                return false;
            }
        }
    }

}
