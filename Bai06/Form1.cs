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

namespace Bai06
{
    public partial class FormCopyFolder : Form
    {
        private const int awaitTime = 100;
        public FormCopyFolder()
        {
            InitializeComponent();
        }

        private void buttonChooseSource_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            folderDialog.ShowDialog();
            
            textBoxSourcePath.Text = folderDialog.SelectedPath.ToString();
        }

        private void buttonChooseDestination_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            folderDialog.ShowDialog();

            textBoxDestinationPath.Text = folderDialog.SelectedPath.ToString();
        }

        private async void buttonProceed_Click(object sender, EventArgs e)
        {
            if (textBoxSourcePath.Text.Length == 0)
            {
                MessageBox.Show("Chưa chọn đường dẫn nguồn!", "Đường dẫn nguồn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (textBoxDestinationPath.Text.Length == 0)
            {
                MessageBox.Show("Chưa chọn đường dẫn đích!", "Đường dẫn đích", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sourcePath = textBoxSourcePath.Text;
            string destinationPath = textBoxDestinationPath.Text;

            if (string.IsNullOrWhiteSpace(sourcePath) || !Directory.Exists(sourcePath) || sourcePath.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                MessageBox.Show("Đường dẫn folder nguồn không hợp lệ! Xin hãy nhập lại.", "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(destinationPath) || !Directory.Exists(destinationPath) || destinationPath.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                MessageBox.Show("Đường dẫn folder đích không hợp lệ! Xin hãy nhập lại.", "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] files = Directory.GetFiles(sourcePath);
            string[] folders = Directory.GetDirectories(sourcePath);

            progressBarProgression.Minimum = 0;
            progressBarProgression.Maximum = files.Length;
            progressBarProgression.Value = 0;

            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destinationFile = Path.Combine(destinationPath, fileName);

                toolStripStatusProgressStatus.Text = "Đang sao chép: " + Path.Combine(sourcePath, fileName).ToString();
                progressBarProgression.Increment(1);
                await Task.Delay(awaitTime);
                File.Copy(file, destinationFile, true);
            }

            progressBarProgression.Value = files.Length;
            toolStripStatusProgressStatus.Text = "Đã sao chép xong!";
        }
    }
}
