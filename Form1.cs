using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MergeArraysApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ButtonMergeArrays_Click(object sender, EventArgs e)
        {
            // Проверяем, выбраны ли оба массива
            if (listBoxArray1.SelectedItem == null || listBoxArray2.SelectedItem == null)
            {
                labelResult.Text = "Ошибка: Выберите массивы из обоих списков!";
                return;
            }

            try
            {
                // Получаем выбранные строки и преобразуем их в массивы
                int[] array1 = ParseArrayString(listBoxArray1.SelectedItem.ToString());
                int[] array2 = ParseArrayString(listBoxArray2.SelectedItem.ToString());

                // Проверяем, являются ли массивы неубывающими
                if (!IsNonDecreasing(array1))
                {
                    labelResult.Text = "Ошибка: Первый массив не является неубывающим!";
                    return;
                }

                if (!IsNonDecreasing(array2))
                {
                    labelResult.Text = "Ошибка: Второй массив не является неубывающим!";
                    return;
                }

                // Объединяем массивы без дубликатов
                int[] result = MergeArraysWithoutDuplicates(array1, array2);

                // Выводим результат
                labelResult.Text = $"Массив 1: {string.Join(", ", array1)}\n" +
                                  $"Массив 2: {string.Join(", ", array2)}\n" +
                                  $"Результат: {string.Join(", ", result)}";
            }
            catch (Exception ex)
            {
                labelResult.Text = $"Ошибка: {ex.Message}";
            }
        }

        private int[] ParseArrayString(string arrayString)
        {
            // Удаляем лишние пробелы и разбиваем строку
            string[] parts = arrayString.Trim().Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
                return new int[0];

            int[] result = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out result[i]))
                    throw new Exception($"Некорректное число: {parts[i]}");
            }
            return result;
        }

        private bool IsNonDecreasing(int[] array)
        {
            if (array.Length <= 1)
                return true;

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < array[i - 1])
                    return false;
            }
            return true;
        }

        private int[] MergeArraysWithoutDuplicates(int[] array1, int[] array2)
        {
            // Используем HashSet для автоматического удаления дубликатов
            HashSet<int> set = new HashSet<int>();

            // Добавляем все элементы из первого массива
            foreach (int num in array1)
                set.Add(num);

            // Добавляем все элементы из второго массива
            foreach (int num in array2)
                set.Add(num);

            // Преобразуем HashSet в массив и сортируем
            int[] result = set.ToArray();
            Array.Sort(result);

            return result;
        }
    }
}