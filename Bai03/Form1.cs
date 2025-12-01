using AxWMPLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai03
{
    public partial class FormMediaPlayer : Form
    {
        public FormMediaPlayer()
        {
            InitializeComponent();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog NewFile = new OpenFileDialog();
            NewFile.Filter = "mp4 file (*.mp4)|*.mp4|avi file (*.avi)|*.avi|mpeg file (*.mpeg)|*.mpeg|wav file (*.wav)|*.wav|midi file (*.midi)|*.midi|mp3 file (*.mp3)|*.mp3";
            if (NewFile.ShowDialog() == DialogResult.OK )
            {
                string FileToOpen = NewFile.FileName;
                axWindowsMediaPlayerVideo.URL = NewFile.FileName;
                axWindowsMediaPlayerVideo.Ctlcontrols.play();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void toolStripStatusLabelDateAndTime_Click(object sender, EventArgs e)
        {
            toolStripStatusLabelDateAndTime.Text = "Hôm nay là ngày " + DateTime.Now.ToString("dd/MM/yyyy") + " - Bây giờ là " + DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void timerUpdateDateTime_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabelDateAndTime.Text = "Hôm nay là ngày " + DateTime.Now.ToString("dd/MM/yyyy") + " - Bây giờ là " + DateTime.Now.ToString("hh:mm:ss tt");
        }
    }
}
