using System;
using System.Drawing;
using System.Windows.Forms;
namespace LAB11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Мои заметки";
            this.Size = new Size(800, 600);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            this.Controls.Add(split);

            Panel panel1 = new Panel();
            panel1.Dock = DockStyle.Top;
            panel1.Height = 60;
            panel1.BackColor = Color.LightPink;
            this.Controls.Add(panel1);

            Label labelTitle = new Label();
            labelTitle.Text = "МОИ ЗАМЕТКИ";
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            panel1.Controls.Add(labelTitle);

            Panel panelBottom = new Panel();
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.BackColor = Color.LightPink;
            panelBottom.Height = 30;
            this.Controls.Add(panelBottom);

            Label labelStatus = new Label();
            labelStatus.Name = "lblStatus";
            labelStatus.Text = "Готово";
            labelStatus.Dock = DockStyle.Fill;
            labelStatus.TextAlign = ContentAlignment.MiddleCenter;
            panelBottom.Controls.Add(labelStatus);

            Label labelListTitle = new Label();
            labelListTitle.Text = "Список заметок";
            labelListTitle.Dock = DockStyle.Top;
            labelListTitle.Height = 60;
            labelListTitle.TextAlign = ContentAlignment.MiddleCenter;

            ListBox listBoxNotes = new ListBox();
            listBoxNotes.Dock = DockStyle.Fill;
            listBoxNotes.Items.Add("-Покупки");
            listBoxNotes.Items.Add("-Подарки");
            listBoxNotes.Items.Add("-Украшение");
            split.Panel1.Controls.Add(listBoxNotes);
            split.Panel1.Controls.Add(labelListTitle);

            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            split.Panel2.Controls.Add(tabControl);

            TabPage pageNotes = new TabPage("Заметки");
            TabPage pageAbout = new TabPage("О программе");
            tabControl.TabPages.Add(pageNotes);
            tabControl.TabPages.Add(pageAbout);

            GroupBox groupBoxNote = new GroupBox();
            groupBoxNote.Dock = DockStyle.Fill;
            groupBoxNote.Text = "Текст заметки";
            groupBoxNote.Padding = new Padding(10);

            TextBox textBoxNote = new TextBox();
            textBoxNote.Name = "textBoxNote";
            textBoxNote.Multiline = true;
            textBoxNote.Dock = DockStyle.Fill;
            textBoxNote.ScrollBars = ScrollBars.Vertical;
            groupBoxNote.Controls.Add(textBoxNote);

            pageNotes.Controls.Add(groupBoxNote);

            FlowLayoutPanel flowButtons = new FlowLayoutPanel();
            flowButtons.Dock = DockStyle.Bottom;
            flowButtons.Height = 50;
            flowButtons.Padding = new Padding(10);

            Button btnSave = new Button();
            btnSave.Name = "btnSave";
            btnSave.Text = "Сохранить";
            btnSave.AutoSize = true;
            flowButtons.Controls.Add(btnSave);

            Button btnClear = new Button();
            btnClear.Name = "btnClear";
            btnClear.Text = "Очистить";
            btnClear.AutoSize = true;
            flowButtons.Controls.Add(btnClear);

            pageNotes.Controls.Add(flowButtons);

            Label lblAbout = new Label();
            lblAbout.Text = "Разработчик: Ангелина Еремич\nЛабораторная работа 11";
            lblAbout.AutoSize = true;
            lblAbout.Location = new Point(20, 20);
            pageAbout.Controls.Add(lblAbout);

            btnSave.Click += (sender, e) =>
            {
                labelStatus.Text = "Заметка сохранена";
            };

            btnClear.Click += (sender, e) =>
            {
                textBoxNote.Clear();
                labelStatus.Text = "Готово";
            };
        }
    }
}
