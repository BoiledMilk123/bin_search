using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BinarySearchCourseWork;

public class Storage
{
    public List<Condition> _storageCondtitions;

    public int _currentStep;

    /// <summary>
    /// Разделитель для записи информации по объекту в файл
    /// </summary>
    private static readonly string _separator = ":";

    private readonly string _conditionKey = "ConditionStorage";

    /// <summary>
    /// LOAD DATA
    /// </summary>
    /// <param name="filename"></param>
    /// <returns></returns>
    public bool LoadData(string filename)
    {
        if (!File.Exists(filename)) return false;

        using (StreamReader reader = new StreamReader(filename))
        {
            string line = reader.ReadLine();

            if (line == null || !line.Equals(_conditionKey))
            {
                return false;
            }

            _storageCondtitions.Clear();

            while (line != null)
            {
                string[] record = line.Split(_separator, StringSplitOptions.RemoveEmptyEntries);

                if (record.Length != 4)
                {
                    line = reader.ReadLine();
                    continue;
                }

                List<int> _arrayConditions = JsonSerializer.Deserialize<List<int>>(record[0]);
                int _left = int.Parse(record[1]);
                int _right = int.Parse(record[2]);
                int _mid = int.Parse(record[3]);

                Condition condition = new Condition(_arrayConditions, _left, _right, _mid);

                _storageCondtitions.Add(condition);

                line = reader.ReadLine();
            }
        }

        return true;
    }


    /// <summary>
    /// Сохранение информации в файл
    /// </summary>
    /// <param name="filename">Путь и имя файла</param>
    /// <returns>true - сохранение прошло успешно, false - ошибка при сохранении данных</returns>
    public bool SaveData(string filename)
    {
        if (File.Exists(filename))
        {
            File.Delete(filename);
        }
        if (_storageCondtitions.Count == 0) return false;

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_conditionKey);
            foreach (Condition value in _storageCondtitions)
            {
                string data = string.Join(_separator, value.GetDataForSave());
                writer.WriteLine(data);
            }
        }
        return true;
    }

    public Storage()
    {
        _storageCondtitions = new List<Condition>();
    }
    public void Add(Condition array)
    {
        _storageCondtitions.Add(array);
    }
    public Condition? Movement(MovementType value)
    {
        if (_currentStep + (int)value < 0 || _currentStep + (int)value >= _storageCondtitions.Count) return null;
        if(value == MovementType.Restart)
        {
            _currentStep = 0;
            return _storageCondtitions[_currentStep];
        }
        _currentStep += (int)value;
        return _storageCondtitions[_currentStep];
    }
}
