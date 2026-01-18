using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BinarySearchCourseWork.Forms;

public partial class InputForm : Form
{
    Parameter _array;

    Visualizer Visualizer;

    private event Action<Parameter>? _arrayDelegate;

    public InputForm()
    {
        InitializeComponent();
        _array = new Parameter();
        Visualizer = new Visualizer();
    }

    private void buttonAdd_Click(object sender, EventArgs e)
    {

        _array.Add((int)numericUpDownAdd.Value);
        Visualizer.DrawArray(pictureBoxArray, _array.Array);
    }

    private void buttonDel_Click(object sender, EventArgs e)
    {
        _array.Delete((int)numericUpDownDel.Value);
        Visualizer.DrawArray(pictureBoxArray, _array.Array);
    }

    private void buttonAddMassive_Click(object sender, EventArgs e)
    {
        if (_array != null)
        {
            _arrayDelegate?.Invoke(_array);
            Close();
        }
    }
    public void AddEvent(Action<Parameter> arrayDelegate)
    {
        _arrayDelegate += arrayDelegate;
    }

    

}
