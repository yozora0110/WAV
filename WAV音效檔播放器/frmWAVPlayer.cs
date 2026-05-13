using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace WAV音效檔播放器
{
    public partial class frmWAVPlayer : Form
    {
        public frmWAVPlayer()
        {
            InitializeComponent();
        }

    private void btnBrowse_Click(object sender, EventArgs e)
        {
            // 過濾條件設定為 WAV 檔案
            ofdWAVFile.Filter = "WAV Files(*.wav)|*.wav";

            // 打開檔案對話方塊
            if (ofdWAVFile.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = ofdWAVFile.FileName;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            // 檢查是否已選取檔案
            if (string.IsNullOrEmpty(txtPath.Text))
            {
                MessageBox.Show("請先選取 WAV 檔案！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SoundPlayer player1 = new SoundPlayer();        // 建立播放器物件
            player1.SoundLocation = txtPath.Text;          // 指定音效所在路徑
            player1.Load();                                 // 載入音效檔資料
            player1.Play();                                 // 播放音效一次
        }

        private void btnLoop_Click(object sender, EventArgs e)
        {
            // 檢查是否已選取檔案
            if (string.IsNullOrEmpty(txtPath.Text))
            {
                MessageBox.Show("請先選取 WAV 檔案！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 使用完整檔名建立物件
            SoundPlayer player2 = new SoundPlayer(txtPath.Text);
            player2.PlayLooping();                          // 重複播放
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            // 檢查是否已選取檔案
            if (string.IsNullOrEmpty(txtPath.Text))
            {
                return;
            }

            // 使用檔案串流建立物件
            FileStream fswAV = new FileStream(txtPath.Text, FileMode.Open);
            SoundPlayer player3 = new SoundPlayer(fswAV);
            player3.Stop();                                 // 停止播放
            fswAV.Close();                                  // 關閉串流
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmWAVPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("確定要關閉應用程式嗎？", "關閉確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;    // 取消關閉
            }
        }

    }

}
