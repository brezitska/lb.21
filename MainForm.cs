using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace lab_21
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void новийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm child = new ChildForm();
            child.MdiParent = this;
            child.Text = "Новий документ";
            child.Show();
        }

        private void відкритиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "RTF files|*.rtf|Text files|*.txt";

            if (open.ShowDialog() == DialogResult.OK)
            {
                ChildForm child = new ChildForm();
                child.MdiParent = this;

                if (open.FileName.EndsWith(".rtf"))
                    child.Editor.LoadFile(open.FileName, RichTextBoxStreamType.RichText);
                else
                    child.Editor.LoadFile(open.FileName, RichTextBoxStreamType.PlainText);

                child.Text = open.FileName;
                child.Show();
            }
        }

        private void зберегтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm child = this.ActiveMdiChild as ChildForm;

            if (child == null)
            {
                MessageBox.Show("Немає активного документа");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "RTF files|*.rtf";

            if (save.ShowDialog() == DialogResult.OK)
            {
                child.Editor.SaveFile(save.FileName, RichTextBoxStreamType.RichText);
            }
        }

        private void вихідToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void шрифтToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm child = this.ActiveMdiChild as ChildForm;

            if (child == null) return;

            FontDialog fd = new FontDialog();

            if (fd.ShowDialog() == DialogResult.OK)
            {
                child.Editor.SelectionFont = fd.Font;
            }
        }

        private void вирівнятиЛіворучToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm child = this.ActiveMdiChild as ChildForm;

            if (child != null)
                child.Editor.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void вирівнятиПоЦентруToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm child = this.ActiveMdiChild as ChildForm;

            if (child != null)
                child.Editor.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void вирівнятиПраворучToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm child = this.ActiveMdiChild as ChildForm;

            if (child != null)
                child.Editor.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void українськаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            файлToolStripMenuItem.Text = "Файл";
            форматToolStripMenuItem.Text = "Формат";
            моваToolStripMenuItem.Text = "Мова";
            вікноToolStripMenuItem.Text = "Вікно";
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            файлToolStripMenuItem.Text = "File";
            форматToolStripMenuItem.Text = "Format";
            моваToolStripMenuItem.Text = "Language";
            вікноToolStripMenuItem.Text = "Window";
        }

        private void каскадомToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void горизонтальноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void вертикальноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
    }
}
