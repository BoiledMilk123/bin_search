using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace BinarySearchCourseWork;

public class Condition
{
    public List<int> _array;

    public int _leftBorder;

    public int _rightBorder;

    public int _currentElem;

    public Condition(List<int> array, int leftBorder, int rightBorder, int currentElem)
    {
        _array = array;
        _leftBorder = leftBorder;
        _rightBorder = rightBorder;
        _currentElem = currentElem;
    }

    /// <summary>
    /// Получение данных для сохранения в файл
    /// </summary>
    /// <param name="drawningLocomotive"></param>
    /// <returns></returns>
    public string[] GetDataForSave()
    {
        string arrayJson = JsonConvert.SerializeObject(_array);


        return new string[] { arrayJson, _leftBorder.ToString(), _rightBorder.ToString(), _currentElem.ToString() };


    }
}