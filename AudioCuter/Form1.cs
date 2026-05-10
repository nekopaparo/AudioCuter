using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AudioCuter
{
    public partial class Form1 : Form
    {
        private const int MAX_SECONDS = 10800; // 3小時
        private const int TARGET_MB = 90; // 100 MB

        private const string OutputDir = @".\Output";

        private bool _isRunning = false;

        public Form1()
        {
            InitializeComponent();

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
        }

        // 選檔
        private async void btnSelect_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;

            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Media|*.mp3;*.wav;*.aac;*.flac;*.m4a;*.mp4;*.avi;*.mov;*.mkv"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            string inputFile = ofd.FileName;

            txtFile.Text = inputFile;
            txtLog.Clear();
            progressBar1.Value = 0;

            _isRunning = true;
            btnSelect.Enabled = false;

            try
            {
                await RunAsync(inputFile);
                MessageBox.Show("完成");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                ResetUI();
            }
        }

        // 主流程
        private async Task RunAsync(string inputFile)
        {
            string ffmpeg = Path.Combine(Application.StartupPath, "Tools", "ffmpeg.exe");

            if (!File.Exists(ffmpeg))
            {
                throw new Exception("找不到 ffmpeg.exe");
            }

            FileInfo fi = new FileInfo(inputFile);
            lblSize.Text = $"{fi.Length / 1024d / 1024d:F2} MB";

            TimeSpan duration = GetDurationByFFmpeg(ffmpeg, inputFile);

            lblDuration.Text = duration.ToString(@"hh\:mm\:ss");

            int bitrate = CalcBitrate(duration, TARGET_MB);

            AppendLog($"Bitrate: {bitrate}k");
            AppendLog("開始處理...");

            await ConvertVideoToAudioWithSplitAsync(ffmpeg, inputFile, bitrate, duration);

            UpdateProgress(100);
            AppendLog("完成");
        }

        // 轉音檔 + 切割
        private async Task ConvertVideoToAudioWithSplitAsync(string ffmpeg, string inputFile, int bitrateKbps, TimeSpan totalDuration)
        {
            string nameOnly = Path.GetFileNameWithoutExtension(inputFile);

            Directory.CreateDirectory(OutputDir);

            string outputPattern = Path.Combine(OutputDir, $"{nameOnly}_%03d.mp3");

            string args =
                "-hide_banner -loglevel info " +
                $"-i \"{inputFile}\" " +
                "-vn " +
                "-f segment " +
                $"-segment_time {MAX_SECONDS} " +
                "-reset_timestamps 1 " +
                "-c:a libmp3lame " +
                $"-b:a {bitrateKbps}k " +
                $"\"{outputPattern}\"";

            await Task.Run(() =>
            {
                ProcessStartInfo psi = GetFFmpegProcessStartInfo(ffmpeg, args);

                using (Process p = new Process())
                {
                    p.StartInfo = psi;

                    p.ErrorDataReceived += (s, e) =>
                    {
                        if (!string.IsNullOrWhiteSpace(e.Data))
                        {
                            ParseProgress(e.Data, totalDuration);

                            AppendLog(e.Data);
                        }
                    };

                    p.Start();

                    p.BeginErrorReadLine();
                    p.WaitForExit();
                }
            });
        }

        private ProcessStartInfo GetFFmpegProcessStartInfo(string ffmpeg, string args)
        {
            return new ProcessStartInfo
            {
                FileName = ffmpeg,
                Arguments = args,

                UseShellExecute = false,
                RedirectStandardError = true,
                CreateNoWindow = true,

                StandardErrorEncoding = System.Text.Encoding.UTF8
            };
        }

        // bitrate 計算（100MB）
        private int CalcBitrate(TimeSpan duration, int mb)
        {
            double bits = mb * 1024d * 1024d * 8d;

            int kbps = (int)((bits / duration.TotalSeconds) / 1000);

            if (kbps < 32) kbps = 32;
            if (kbps > 320) kbps = 320;

            return kbps;
        }

        // 進度條
        private void ParseProgress(string line, TimeSpan total)
        {
            try
            {
                // 找 time=
                int index = line.IndexOf("time=");
                if (index < 0) return;

                string timePart = line.Substring(index + 5, 11);

                if (!TimeSpan.TryParse(timePart, out TimeSpan current)) return;

                int percent = (int)((current.TotalSeconds / total.TotalSeconds) * 100);

                UpdateProgress(percent);
            }
            catch
            {
                // ignore parse error
            }
        }

        // 進度條更新
        private void UpdateProgress(int value)
        {
            if (progressBar1.InvokeRequired)
            {
                progressBar1.Invoke(new Action<int>(UpdateProgress), value);
                return;
            }

            progressBar1.Value =
                Math.Max(0, Math.Min(100, value));
        }

        // UI Log
        private void AppendLog(string msg)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action<string>(AppendLog), msg);
                return;
            }

            txtLog.AppendText(msg + Environment.NewLine);
        }

        // 取得時間
        private TimeSpan GetDurationByFFmpeg(string ffmpeg, string file)
        {
            ProcessStartInfo psi = GetFFmpegProcessStartInfo(ffmpeg, $"-i \"{file}\"");

            using (Process p = Process.Start(psi))
            {
                string output = p.StandardError.ReadToEnd();
                p.WaitForExit();

                string pattern = "Duration: ";
                int idx = output.IndexOf(pattern);

                if (idx >= 0)
                {
                    string time = output.Substring(idx + 10, 11);

                    if (TimeSpan.TryParse(time, out var ts))
                        return ts;
                }
            }

            return TimeSpan.Zero;
        }

        // Reset UI
        private void ResetUI()
        {
            _isRunning = false;
            btnSelect.Enabled = true;
            progressBar1.Value = 0;
            AppendLog("等待下一個檔案...");
        }

        // 開啟資料夾
        private void btnDirOpen_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(OutputDir);
                Process.Start(OutputDir);
            }
            catch(Exception ex)
            {
                AppendLog(ex.ToString());
            }
        }
    }
}
