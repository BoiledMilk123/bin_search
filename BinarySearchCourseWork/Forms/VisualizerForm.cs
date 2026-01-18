using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BinarySearchCourseWork.Forms
{
    public partial class VisualizerForm : Form
    {
        public Control _algorithm = new Control();

        public Visualizer Visualizer;

        private bool _timer;

        public VisualizerForm()
        {
            InitializeComponent();
            Visualizer = new Visualizer();
        }

        private void buttonCreateMassive_Click(object sender, EventArgs e)
        {
            InputForm form = new();
            form.Show();
            form.AddEvent(SetArray);
        }

        private void SetArray(Parameter array)
        {
            if (array == null)
            {
                return;
            }

            _algorithm = new Control(array);
            Visualizer.DrawAlgorithm(pictureBoxVisual, _algorithm.Storage.Movement(MovementType.Restart));
        }



        private async void buttonStart_Click(object sender, EventArgs e)
        {
            if (_algorithm.Realizer == null) return;
            buttonPrevStep.Enabled = false;
            buttonNextStep.Enabled = false;
            buttonStop.Enabled = true;
            _timer = true;
            Condition? currentCondition = _algorithm.Storage?.Movement(MovementType.Next);
            while (currentCondition != null && _timer)
            {
                Visualizer.DrawAlgorithm(pictureBoxVisual, currentCondition);
                currentCondition = _algorithm.Storage?.Movement(MovementType.Next);
                await Task.Delay(1500);
            }
            buttonPrevStep.Enabled = true;
            buttonNextStep.Enabled = true;
        }

        private void buttonNextStep_Click(object sender, EventArgs e)
        {
            Visualizer.DrawAlgorithm(pictureBoxVisual, _algorithm.Storage.Movement(MovementType.Next));
        }

        private void buttonPrevStep_Click(object sender, EventArgs e)
        {
            Visualizer.DrawAlgorithm(pictureBoxVisual, _algorithm.Storage.Movement(MovementType.Previous));
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            if (_algorithm.Realizer == null) { return; }
            Parameter param = new Parameter(_algorithm.Realizer._array);
            param._value = ((int)numericUpDown.Value);
            _algorithm = new Control(param);
            buttonNextStep.Enabled = true;
            buttonPrevStep.Enabled = true;
            buttonStart.Enabled = true;
            Visualizer.DrawAlgorithm(pictureBoxVisual, _algorithm.Storage.Movement(MovementType.Restart));
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            _timer = false;
        }

        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (_algorithm.Storage.SaveData(saveFileDialog.FileName))
                {
                    MessageBox.Show("Сохранение прошло успешно", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Не сохранилось", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (_algorithm.Storage.LoadData(openFileDialog.FileName))
                {
                    MessageBox.Show("Загрузка прошла успешно", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _algorithm.Realizer = new Realizer(_algorithm.Storage._storageCondtitions[0]._array);
                    buttonNextStep.Enabled = true;
                    buttonPrevStep.Enabled = true;
                    buttonStart.Enabled = true;
                    Visualizer.DrawAlgorithm(pictureBoxVisual, _algorithm.Storage.Movement(MovementType.Restart));
                }
                else
                {
                    MessageBox.Show("Не сохранилось", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void инструкцияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new InfoForm();
            form.Show();
        }
    }
}
