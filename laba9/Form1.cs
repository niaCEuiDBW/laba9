using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace laba9
{
    public partial class Form1 : Form
    {

        private bool isCalculating = false;

        public Form1()
        {
            InitializeComponent();


            textBoxRows.KeyPress += TextBoxDigitsOnly_KeyPress;
            textBoxCols.KeyPress += TextBoxDigitsOnly_KeyPress;

           

        }
        private void TextBoxDigitsOnly_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void buttonInitGrid_Click(object sender, EventArgs e)
        {
            int rows, cols;

            if (!int.TryParse(textBoxRows.Text.Trim(), out rows) || rows <= 0)
            {
                MessageBox.Show("Введите корректное число строк (M)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxCols.Text.Trim(), out cols) || cols <= 0)
            {
                MessageBox.Show("Введите корректное число столбцов (N)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

     
            isCalculating = true;

            dataGridViewMatrix.Rows.Clear();
            dataGridViewMatrix.ColumnCount = cols;
            dataGridViewMatrix.RowCount = rows;

        
            for (int j = 0; j < cols; j++)
            {
                dataGridViewMatrix.Columns[j].Width = 55;
                dataGridViewMatrix.Columns[j].HeaderText = $"Y{j + 1}";

               
                if (radioButtonManual.Checked && (j + 1) % 3 == 0)
                {
                    dataGridViewMatrix.Columns[j].ReadOnly = true;
                    dataGridViewMatrix.Columns[j].DefaultCellStyle.BackColor = Color.LightGray;
                }
                else
                {
                    dataGridViewMatrix.Columns[j].ReadOnly = false;
                    dataGridViewMatrix.Columns[j].DefaultCellStyle.BackColor = Color.White;
                }
            }

          
            if (radioButtonAuto.Checked)
            {
                Random rand = new Random();
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                     
                        dataGridViewMatrix.Rows[i].Cells[j].Value = rand.Next(-30, 31);
                    }
                }

                RecalculateAllAutoColumns();
            }

            isCalculating = false;
            listBoxResult.Items.Clear();
            labelStatus.Text = "Статус: Таблица готова к работе.";
            labelStatus.ForeColor = Color.Green;
        }

        private void dataGridViewMatrix_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        
            if (isCalculating || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            int colIndex = e.ColumnIndex;
            int rowIndex = e.RowIndex;

            
            int group = colIndex / 3;
            int autoColIndex = group * 3 + 2;

            
            if (autoColIndex < dataGridViewMatrix.ColumnCount)
            {
                CalculateAutoCell(rowIndex, autoColIndex);
            }
        }

        private void CalculateAutoCell(int rowIndex, int autoColIndex)
        {
            if (autoColIndex < 2) return;

            isCalculating = true;

            var cell1 = dataGridViewMatrix.Rows[rowIndex].Cells[autoColIndex - 2].Value;
            var cell2 = dataGridViewMatrix.Rows[rowIndex].Cells[autoColIndex - 1].Value;

            double val1 = 0, val2 = 0;
            bool parse1 = cell1 != null && double.TryParse(cell1.ToString()?.Replace('.', ','), out val1);
            bool parse2 = cell2 != null && double.TryParse(cell2.ToString()?.Replace('.', ','), out val2);

            if (parse1 && parse2)
            {
                
                dataGridViewMatrix.Rows[rowIndex].Cells[autoColIndex].Value = Math.Round(val1 - val2, 2);
            }
            else
            {
                dataGridViewMatrix.Rows[rowIndex].Cells[autoColIndex].Value = "";
            }

            isCalculating = false; 
        }

        private void RecalculateAllAutoColumns()
        {
            int rows = dataGridViewMatrix.RowCount;
            int cols = dataGridViewMatrix.ColumnCount;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 2; j < cols; j += 3)
                {
                    CalculateAutoCell(i, j);
                }
            }
        }

        private void radioButtonManual_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void buttonProcess_Click(object sender, EventArgs e)
        {
            int rows = dataGridViewMatrix.RowCount;
            int cols = dataGridViewMatrix.ColumnCount;

            if (rows == 0 || cols == 0)
            {
                MessageBox.Show("Таблица пуста! Сначала постройте и заполните матрицу.", "Ошибка данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            List<int> selectedList = new List<int>();

            try
            {
             
                if (radioButtonByRows.Checked)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        int nonNegativeCount = 0;
                        for (int j = 0; j < cols; j++)
                        {
                            var cellVal = dataGridViewMatrix.Rows[i].Cells[j].Value;
                            if (cellVal == null || string.IsNullOrWhiteSpace(cellVal.ToString()))
                            {
                                MessageBox.Show($"Обнаружена пустая ячейка в строке {i + 1}, столбце {j + 1}! Заполните все поля.", "Ошибка расчета", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            double value = double.Parse(cellVal.ToString()!.Replace('.', ','), CultureInfo.CurrentCulture);

                           
                            if (value >= 0)
                            {
                                nonNegativeCount++;
                            }
                        }
                        selectedList.Add(nonNegativeCount); 
                    }
                }
               
                else
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int nonNegativeCount = 0;
                        for (int i = 0; i < rows; i++)
                        {
                            var cellVal = dataGridViewMatrix.Rows[i].Cells[j].Value;
                            if (cellVal == null || string.IsNullOrWhiteSpace(cellVal.ToString()))
                            {
                                MessageBox.Show($"Обнаружена пустая ячейка в строке {i + 1}, столбце {j + 1}!", "Ошибка расчета", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            double value = double.Parse(cellVal.ToString()!.Replace('.', ','), CultureInfo.CurrentCulture);

                            
                            if (value >= 0)
                            {
                                nonNegativeCount++;
                            }
                        }
                        selectedList.Add(nonNegativeCount); 
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Не удалось считать матрицу. Проверьте, что в ячейках введены корректные числа!", "Ошибка формата");
                return;
            }

         
            int[] resultArray = selectedList.ToArray();

           
            listBoxResult.Items.Clear();
            listBoxResult.Items.Add("Полученный массив до сортировки:");
            listBoxResult.Items.Add(string.Join(" ; ", resultArray));
            listBoxResult.Items.Add("------------------------------------");

        
            for (int i = 1; i < resultArray.Length; i++)
            {
                int key = resultArray[i];
                int j = i - 1;

            
                while (j >= 0 && resultArray[j] > key)
                {
                    resultArray[j + 1] = resultArray[j];
                    j = j - 1;
                }
                resultArray[j + 1] = key;
            }

          
            listBoxResult.Items.Add("Отсортированный массив (Метод Вставок):");
            listBoxResult.Items.Add(string.Join(" ; ", resultArray));

            labelStatus.Text = "Статус: Расчет и сортировка выполнены успешно.";
            labelStatus.ForeColor = Color.Blue;
        }

    }
}
