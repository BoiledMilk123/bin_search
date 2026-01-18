namespace BinarySearchCourseWork.Forms
{
    partial class VisualizerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            numericUpDown = new NumericUpDown();
            buttonFind = new Button();
            buttonNextStep = new Button();
            buttonPrevStep = new Button();
            buttonStart = new Button();
            buttonCreateMassive = new Button();
            panel1 = new Panel();
            buttonStop = new Button();
            pictureBoxVisual = new PictureBox();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            saveFileToolStripMenuItem = new ToolStripMenuItem();
            openFileToolStripMenuItem = new ToolStripMenuItem();
            инструкцияToolStripMenuItem = new ToolStripMenuItem();
            saveFileDialog = new SaveFileDialog();
            openFileDialog = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)numericUpDown).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxVisual).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // numericUpDown
            // 
            numericUpDown.Location = new Point(12, 23);
            numericUpDown.Name = "numericUpDown";
            numericUpDown.Size = new Size(120, 23);
            numericUpDown.TabIndex = 0;
            // 
            // buttonFind
            // 
            buttonFind.BackColor = SystemColors.ButtonHighlight;
            buttonFind.Location = new Point(149, 17);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(119, 40);
            buttonFind.TabIndex = 1;
            buttonFind.Text = "Задать искомое значение";
            buttonFind.UseVisualStyleBackColor = false;
            buttonFind.Click += buttonFind_Click;
            // 
            // buttonNextStep
            // 
            buttonNextStep.BackColor = SystemColors.ButtonHighlight;
            buttonNextStep.Enabled = false;
            buttonNextStep.Location = new Point(581, 6);
            buttonNextStep.Name = "buttonNextStep";
            buttonNextStep.Size = new Size(207, 40);
            buttonNextStep.TabIndex = 2;
            buttonNextStep.Text = "Следующий шаг";
            buttonNextStep.UseVisualStyleBackColor = false;
            buttonNextStep.Click += buttonNextStep_Click;
            // 
            // buttonPrevStep
            // 
            buttonPrevStep.BackColor = SystemColors.ButtonHighlight;
            buttonPrevStep.Enabled = false;
            buttonPrevStep.Location = new Point(581, 52);
            buttonPrevStep.Name = "buttonPrevStep";
            buttonPrevStep.Size = new Size(207, 40);
            buttonPrevStep.TabIndex = 3;
            buttonPrevStep.Text = "Предыдущий шаг";
            buttonPrevStep.UseVisualStyleBackColor = false;
            buttonPrevStep.Click += buttonPrevStep_Click;
            // 
            // buttonStart
            // 
            buttonStart.BackColor = SystemColors.ButtonHighlight;
            buttonStart.Enabled = false;
            buttonStart.Location = new Point(439, 6);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(119, 40);
            buttonStart.TabIndex = 4;
            buttonStart.Text = "Запустить алгоритм";
            buttonStart.UseVisualStyleBackColor = false;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonCreateMassive
            // 
            buttonCreateMassive.BackColor = SystemColors.ButtonHighlight;
            buttonCreateMassive.Location = new Point(290, 17);
            buttonCreateMassive.Name = "buttonCreateMassive";
            buttonCreateMassive.Size = new Size(119, 40);
            buttonCreateMassive.TabIndex = 5;
            buttonCreateMassive.Text = "Конструктор массива";
            buttonCreateMassive.UseVisualStyleBackColor = false;
            buttonCreateMassive.Click += buttonCreateMassive_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonStop);
            panel1.Controls.Add(buttonStart);
            panel1.Controls.Add(buttonCreateMassive);
            panel1.Controls.Add(numericUpDown);
            panel1.Controls.Add(buttonFind);
            panel1.Controls.Add(buttonPrevStep);
            panel1.Controls.Add(buttonNextStep);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 24);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 96);
            panel1.TabIndex = 6;
            // 
            // buttonStop
            // 
            buttonStop.BackColor = SystemColors.ButtonHighlight;
            buttonStop.Enabled = false;
            buttonStop.Location = new Point(439, 52);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(119, 40);
            buttonStop.TabIndex = 6;
            buttonStop.Text = "Остановить алгоритм";
            buttonStop.UseVisualStyleBackColor = false;
            buttonStop.Click += buttonStop_Click;
            // 
            // pictureBoxVisual
            // 
            pictureBoxVisual.BackColor = Color.PaleGreen;
            pictureBoxVisual.Dock = DockStyle.Fill;
            pictureBoxVisual.Location = new Point(0, 120);
            pictureBoxVisual.Name = "pictureBoxVisual";
            pictureBoxVisual.Size = new Size(800, 330);
            pictureBoxVisual.TabIndex = 7;
            pictureBoxVisual.TabStop = false;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, инструкцияToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 8;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saveFileToolStripMenuItem, openFileToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // saveFileToolStripMenuItem
            // 
            saveFileToolStripMenuItem.Name = "saveFileToolStripMenuItem";
            saveFileToolStripMenuItem.Size = new Size(154, 22);
            saveFileToolStripMenuItem.Text = "Сохранить как";
            saveFileToolStripMenuItem.Click += saveFileToolStripMenuItem_Click;
            // 
            // openFileToolStripMenuItem
            // 
            openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
            openFileToolStripMenuItem.Size = new Size(154, 22);
            openFileToolStripMenuItem.Text = "Открыть как";
            openFileToolStripMenuItem.Click += openFileToolStripMenuItem_Click;
            // 
            // инструкцияToolStripMenuItem
            // 
            инструкцияToolStripMenuItem.Name = "инструкцияToolStripMenuItem";
            инструкцияToolStripMenuItem.Size = new Size(85, 20);
            инструкцияToolStripMenuItem.Text = "Инструкция";
            инструкцияToolStripMenuItem.Click += инструкцияToolStripMenuItem_Click;
            // 
            // saveFileDialog
            // 
            saveFileDialog.Filter = "txt file|*.txt";
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog1";
            openFileDialog.Filter = "txt file|*.txt";
            // 
            // VisualizerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBoxVisual);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "VisualizerForm";
            Text = "Визуализация бинарного поиска";
            ((System.ComponentModel.ISupportInitialize)numericUpDown).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxVisual).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDown;
        private Button buttonFind;
        private Button buttonNextStep;
        private Button buttonPrevStep;
        private Button buttonStart;
        private Button buttonCreateMassive;
        private Panel panel1;
        private PictureBox pictureBoxVisual;
        private Button buttonStop;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem saveFileToolStripMenuItem;
        private ToolStripMenuItem openFileToolStripMenuItem;
        private ToolStripMenuItem инструкцияToolStripMenuItem;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;
    }
}