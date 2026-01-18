namespace BinarySearchCourseWork.Forms
{
    partial class InputForm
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
            numericUpDownAdd = new NumericUpDown();
            buttonAdd = new Button();
            buttonDel = new Button();
            numericUpDownDel = new NumericUpDown();
            buttonAddMassive = new Button();
            pictureBoxArray = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAdd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxArray).BeginInit();
            SuspendLayout();
            // 
            // numericUpDownAdd
            // 
            numericUpDownAdd.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            numericUpDownAdd.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            numericUpDownAdd.Location = new Point(12, 21);
            numericUpDownAdd.MaximumSize = new Size(120, 0);
            numericUpDownAdd.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
            numericUpDownAdd.MinimumSize = new Size(120, 0);
            numericUpDownAdd.Name = "numericUpDownAdd";
            numericUpDownAdd.Size = new Size(120, 23);
            numericUpDownAdd.TabIndex = 0;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonAdd.BackColor = SystemColors.ButtonHighlight;
            buttonAdd.Location = new Point(138, 12);
            buttonAdd.Margin = new Padding(5, 3, 5, 3);
            buttonAdd.MaximumSize = new Size(129, 40);
            buttonAdd.MinimumSize = new Size(129, 40);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(129, 40);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Добавить элемент";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDel
            // 
            buttonDel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonDel.AutoSize = true;
            buttonDel.BackColor = SystemColors.ButtonHighlight;
            buttonDel.Location = new Point(533, 12);
            buttonDel.Margin = new Padding(5, 3, 5, 3);
            buttonDel.MaximumSize = new Size(129, 40);
            buttonDel.MinimumSize = new Size(129, 40);
            buttonDel.Name = "buttonDel";
            buttonDel.Size = new Size(129, 40);
            buttonDel.TabIndex = 3;
            buttonDel.Text = "Удалить элемент";
            buttonDel.UseVisualStyleBackColor = false;
            buttonDel.Click += buttonDel_Click;
            // 
            // numericUpDownDel
            // 
            numericUpDownDel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            numericUpDownDel.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            numericUpDownDel.Location = new Point(668, 23);
            numericUpDownDel.MaximumSize = new Size(120, 0);
            numericUpDownDel.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
            numericUpDownDel.MinimumSize = new Size(120, 0);
            numericUpDownDel.Name = "numericUpDownDel";
            numericUpDownDel.Size = new Size(120, 23);
            numericUpDownDel.TabIndex = 2;
            // 
            // buttonAddMassive
            // 
            buttonAddMassive.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonAddMassive.BackColor = Color.PaleGreen;
            buttonAddMassive.Location = new Point(333, 12);
            buttonAddMassive.Margin = new Padding(5, 3, 5, 3);
            buttonAddMassive.MaximumSize = new Size(129, 40);
            buttonAddMassive.MinimumSize = new Size(129, 40);
            buttonAddMassive.Name = "buttonAddMassive";
            buttonAddMassive.Size = new Size(129, 40);
            buttonAddMassive.TabIndex = 5;
            buttonAddMassive.Text = "Создать массив";
            buttonAddMassive.UseVisualStyleBackColor = false;
            buttonAddMassive.Click += buttonAddMassive_Click;
            // 
            // pictureBoxArray
            // 
            pictureBoxArray.BackColor = Color.PaleGreen;
            pictureBoxArray.Dock = DockStyle.Bottom;
            pictureBoxArray.Location = new Point(0, 58);
            pictureBoxArray.Name = "pictureBoxArray";
            pictureBoxArray.Size = new Size(832, 392);
            pictureBoxArray.TabIndex = 6;
            pictureBoxArray.TabStop = false;
            // 
            // InputForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 450);
            Controls.Add(pictureBoxArray);
            Controls.Add(buttonAddMassive);
            Controls.Add(buttonDel);
            Controls.Add(numericUpDownDel);
            Controls.Add(buttonAdd);
            Controls.Add(numericUpDownAdd);
            Name = "InputForm";
            Text = "Конструктор массива";
            ((System.ComponentModel.ISupportInitialize)numericUpDownAdd).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDel).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxArray).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDownAdd;
        private Button buttonAdd;
        private Button buttonDel;
        private NumericUpDown numericUpDownDel;
        private Button buttonAddMassive;
        private PictureBox pictureBoxArray;
    }
}