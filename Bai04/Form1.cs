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

namespace Bai04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadAllFontsToComboBox();
            EnableFormatButtons(false);
        }

        private void toolStripMenuItemExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            DialogResult = fontDialog.ShowDialog();
            if (DialogResult == DialogResult.Cancel) return;
            richTextBoxMain.SelectionFont = fontDialog.Font;
        }

        private void EnableFormatButtons(bool enable)
        {
            toolStripComboBoxFont.Enabled = enable;
            toolStripComboBoxTextSize.Enabled = enable;
            toolStripButtonBold.Enabled = enable;
            toolStripButtonItalic.Enabled = enable;
            toolStripButtonUnderline.Enabled = enable;
        }

        private void LoadAllFontsToComboBox()
        {
            toolStripComboBoxFont.Items.Clear();

            FontFamily[] fontFamilies = FontFamily.Families;

            foreach (FontFamily fontFamily in fontFamilies)
            {             
                toolStripComboBoxFont.Items.Add(fontFamily.Name);
            }
        }

        private void richTextBoxMain_SelectionChanged(object sender, EventArgs e)
        {
            if (richTextBoxMain.SelectionLength > 0)
            {
                if (richTextBoxMain.SelectionFont != null)
                {
                    toolStripComboBoxFont.Text = richTextBoxMain.SelectionFont.Name.ToString();
                    toolStripComboBoxTextSize.Text = richTextBoxMain.SelectionFont.Size.ToString();
                }
                else
                {
                    toolStripComboBoxFont.Text = "";
                    toolStripComboBoxTextSize.Text = "";
                }
                EnableFormatButtons(true);
            }
            else
            {
                toolStripComboBoxFont.Text = "";
                toolStripComboBoxTextSize.Text = "";
                EnableFormatButtons(false);
            }
        }

        private void toolStripButtonUnderline_Click(object sender, EventArgs e)
        {
            if (richTextBoxMain.SelectionLength > 0)
            {
                Font currentFont = richTextBoxMain.SelectionFont;
                FontStyle newStyle;

                if (currentFont != null && currentFont.Underline)
                {
                    newStyle = currentFont.Style;
                    newStyle = newStyle & ~FontStyle.Underline;
                }
                else
                {
                    if (currentFont != null)
                    {
                        newStyle = currentFont.Style | FontStyle.Underline;
                    }
                    else
                    {
                        newStyle = FontStyle.Underline;
                    }
                }

                richTextBoxMain.SelectionFont = new Font(
                    currentFont?.FontFamily ?? richTextBoxMain.Font.FontFamily,
                    currentFont?.Size ?? richTextBoxMain.Font.Size,
                    newStyle
                );

            }
        }

        private void toolStripButtonItalic_Click(object sender, EventArgs e)
        {
            if (richTextBoxMain.SelectionLength > 0)
            {
                Font currentFont = richTextBoxMain.SelectionFont;
                FontStyle newStyle;

                if (currentFont != null && currentFont.Italic)
                {
                    newStyle = currentFont.Style;
                    newStyle = newStyle & ~FontStyle.Italic;
                }
                else
                {
                    if (currentFont != null)
                    {
                        newStyle = currentFont.Style | FontStyle.Italic;
                    }
                    else
                    {
                        newStyle = FontStyle.Italic;
                    }
                }

                richTextBoxMain.SelectionFont = new Font(
                    currentFont?.FontFamily ?? richTextBoxMain.Font.FontFamily,
                    currentFont?.Size ?? richTextBoxMain.Font.Size,
                    newStyle
                );

            }
        }

        private void toolStripButtonBold_Click(object sender, EventArgs e)
        {
            if (richTextBoxMain.SelectionLength > 0)
            {
                Font currentFont = richTextBoxMain.SelectionFont;
                FontStyle newStyle;

                if (currentFont != null && currentFont.Bold)
                {
                    newStyle = currentFont.Style;
                    newStyle = newStyle & ~FontStyle.Bold;
                }
                else
                {
                    if (currentFont != null)
                    {
                        newStyle = currentFont.Style | FontStyle.Bold;
                    }
                    else
                    {
                        newStyle = FontStyle.Bold;
                    }
                }

                richTextBoxMain.SelectionFont = new Font(
                    currentFont?.FontFamily ?? richTextBoxMain.Font.FontFamily,
                    currentFont?.Size ?? richTextBoxMain.Font.Size,
                    newStyle
                );

            }
        }

        private void toolStripComboBoxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richTextBoxMain.SelectionLength > 0 && toolStripComboBoxFont.SelectedItem != null)
            {
                string selectedFontName = toolStripComboBoxFont.SelectedItem.ToString();

                if (string.IsNullOrEmpty(selectedFontName) || selectedFontName.StartsWith("-"))
                    return;

                Font currentFont = richTextBoxMain.SelectionFont;
                float currentSize = currentFont?.Size ?? richTextBoxMain.Font.Size;
                FontStyle currentStyle = currentFont?.Style ?? FontStyle.Regular;

                Font newFont = new Font(selectedFontName, currentSize, currentStyle);
                richTextBoxMain.SelectionFont = newFont;
            }
        }

        private void toolStripComboBoxTextSize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplyTextSize();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void toolStripComboBoxTextSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyTextSize();
        }

        private void toolStripComboBoxTextSize_Leave(object sender, EventArgs e)
        {
            ApplyTextSize();
        }

        private void ApplyTextSize()
        {
            if (richTextBoxMain.SelectionLength > 0 && !string.IsNullOrWhiteSpace(toolStripComboBoxTextSize.Text))
            {
                string sizeText = toolStripComboBoxTextSize.Text.Trim();

                if (float.TryParse(sizeText, out float newSize) && newSize > 0)
                {

                    if (newSize <= 200)
                    {
                        ApplyFontSizeToSelection(newSize);
                    }
                    else
                    {
                        MessageBox.Show("Số quá lớn, xin hãy nhập lại", "Số không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Số không hợp lệ! Xin hãy nhập lại.", "Số không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ApplyFontSizeToSelection(float newSize)
        {
           Font currentFont = richTextBoxMain.SelectionFont;

           if (currentFont != null)
           {
                richTextBoxMain.SelectionFont = new Font(
                    currentFont.FontFamily,
                    newSize,
                    currentFont.Style);
           }
           else
           {
                richTextBoxMain.SelectionFont = new Font(
                    richTextBoxMain.Font.FontFamily,
                    newSize,
                    FontStyle.Regular);
           }
        }

        private void NewFile()
        {
            if (richTextBoxMain.Text.Length > 0)
            {
                DialogResult = MessageBox.Show("Bạn có chắc muốn tạo file mới không?", "Tạo file mới", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DialogResult == DialogResult.Yes)
                {
                    richTextBoxMain.Text = "";
                }
            }
        }

        private void toolStripButtonNewFile_Click(object sender, EventArgs e)
        {
            NewFile();
        }

        private void toolStripMenuItemNewFile_Click(object sender, EventArgs e)
        {
            NewFile();
        }

        private void SaveFile()
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.Title = "Save Document";
                saveFileDialog.DefaultExt = "rtf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = saveFileDialog.FileName;
                        string fileExtension = Path.GetExtension(filePath).ToLower();

                        if (fileExtension == ".rtf")
                        {
                            richTextBoxMain.SaveFile(filePath, RichTextBoxStreamType.RichText);
                        }
                        else if (fileExtension == ".txt")
                        {
                            richTextBoxMain.SaveFile(filePath, RichTextBoxStreamType.PlainText);
                        }
                        else
                        {
                            richTextBoxMain.SaveFile(filePath, RichTextBoxStreamType.RichText);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi không lưu được file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void toolStripButtonSave_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void toolStripMenuItemSave_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void toolStripMenuItemOpenFolder_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.Title = "Open Document";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = openFileDialog.FileName;
                        string fileExtension = Path.GetExtension(filePath).ToLower();

                        if (fileExtension == ".rtf")
                        {
                            richTextBoxMain.LoadFile(filePath, RichTextBoxStreamType.RichText);
                        }
                        else if (fileExtension == ".txt")
                        {
                            richTextBoxMain.LoadFile(filePath, RichTextBoxStreamType.PlainText);
                        }
                        else
                        {
                            try
                            {
                                richTextBoxMain.LoadFile(filePath, RichTextBoxStreamType.RichText);
                            }
                            catch
                            {
                                richTextBoxMain.LoadFile(filePath, RichTextBoxStreamType.PlainText);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Không tải được tệp tin: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }
    }
}
