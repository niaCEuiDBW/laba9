namespace laba9
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            textBoxRows = new TextBox();
            textBoxCols = new TextBox();
            radioButtonAuto = new RadioButton();
            radioButtonManual = new RadioButton();
            buttonInitGrid = new Button();
            dataGridViewMatrix = new DataGridView();
            groupBox1 = new GroupBox();
            radioButtonByCols = new RadioButton();
            radioButtonByRows = new RadioButton();
            buttonProcess = new Button();
            listBoxResult = new ListBox();
            labelStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 40);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 0;
            label1.Text = "Строк (M):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 80);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 1;
            label2.Text = "Столбцов (N):";
            // 
            // textBoxRows
            // 
            textBoxRows.Location = new Point(125, 37);
            textBoxRows.Name = "textBoxRows";
            textBoxRows.Size = new Size(100, 23);
            textBoxRows.TabIndex = 2;
            // 
            // textBoxCols
            // 
            textBoxCols.Location = new Point(130, 77);
            textBoxCols.Name = "textBoxCols";
            textBoxCols.Size = new Size(100, 23);
            textBoxCols.TabIndex = 3;
            // 
            // radioButtonAuto
            // 
            radioButtonAuto.AutoSize = true;
            radioButtonAuto.Checked = true;
            radioButtonAuto.Location = new Point(30, 135);
            radioButtonAuto.Name = "radioButtonAuto";
            radioButtonAuto.Size = new Size(236, 19);
            radioButtonAuto.TabIndex = 4;
            radioButtonAuto.TabStop = true;
            radioButtonAuto.Text = "Автоматически случайными числами";
            radioButtonAuto.UseVisualStyleBackColor = true;
            // 
            // radioButtonManual
            // 
            radioButtonManual.AutoSize = true;
            radioButtonManual.Location = new Point(30, 171);
            radioButtonManual.Name = "radioButtonManual";
            radioButtonManual.Size = new Size(289, 19);
            radioButtonManual.TabIndex = 5;
            radioButtonManual.Text = "Вручную (каждый 3-й столбец рассчитывается)";
            radioButtonManual.UseVisualStyleBackColor = true;
            radioButtonManual.CheckedChanged += radioButtonManual_CheckedChanged;
            // 
            // buttonInitGrid
            // 
            buttonInitGrid.Location = new Point(30, 205);
            buttonInitGrid.Name = "buttonInitGrid";
            buttonInitGrid.Size = new Size(152, 23);
            buttonInitGrid.TabIndex = 6;
            buttonInitGrid.Text = "Построить / Сбросить таблицу";
            buttonInitGrid.UseVisualStyleBackColor = true;
            buttonInitGrid.Click += buttonInitGrid_Click;
            // 
            // dataGridViewMatrix
            // 
            dataGridViewMatrix.AllowUserToAddRows = false;
            dataGridViewMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dataGridViewMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix.Location = new Point(347, 12);
            dataGridViewMatrix.Name = "dataGridViewMatrix";
            dataGridViewMatrix.Size = new Size(405, 192);
            dataGridViewMatrix.TabIndex = 7;
            dataGridViewMatrix.CellContentClick += dataGridViewMatrix_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButtonByCols);
            groupBox1.Controls.Add(radioButtonByRows);
            groupBox1.Location = new Point(30, 265);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(257, 100);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Настройки формирования массива";
            // 
            // radioButtonByCols
            // 
            radioButtonByCols.AutoSize = true;
            radioButtonByCols.Location = new Point(6, 47);
            radioButtonByCols.Name = "radioButtonByCols";
            radioButtonByCols.Size = new Size(152, 19);
            radioButtonByCols.TabIndex = 10;
            radioButtonByCols.Text = "Селекция по столбцам";
            radioButtonByCols.UseVisualStyleBackColor = true;
            // 
            // radioButtonByRows
            // 
            radioButtonByRows.AutoSize = true;
            radioButtonByRows.Checked = true;
            radioButtonByRows.Location = new Point(6, 22);
            radioButtonByRows.Name = "radioButtonByRows";
            radioButtonByRows.Size = new Size(144, 19);
            radioButtonByRows.TabIndex = 9;
            radioButtonByRows.TabStop = true;
            radioButtonByRows.Text = "Селекция по строкам";
            radioButtonByRows.UseVisualStyleBackColor = true;
            radioButtonByRows.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // buttonProcess
            // 
            buttonProcess.Location = new Point(30, 380);
            buttonProcess.Name = "buttonProcess";
            buttonProcess.Size = new Size(257, 23);
            buttonProcess.TabIndex = 9;
            buttonProcess.Text = "Сформировать и отсортировать массив";
            buttonProcess.UseVisualStyleBackColor = true;
            buttonProcess.Click += buttonProcess_Click;
            // 
            // listBoxResult
            // 
            listBoxResult.FormattingEnabled = true;
            listBoxResult.ItemHeight = 15;
            listBoxResult.Location = new Point(362, 247);
            listBoxResult.Name = "listBoxResult";
            listBoxResult.Size = new Size(295, 169);
            listBoxResult.TabIndex = 10;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(684, 388);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(205, 15);
            labelStatus.TabIndex = 11;
            labelStatus.Text = "Статус: Ожидание инициализации...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(936, 499);
            Controls.Add(labelStatus);
            Controls.Add(listBoxResult);
            Controls.Add(buttonProcess);
            Controls.Add(groupBox1);
            Controls.Add(dataGridViewMatrix);
            Controls.Add(buttonInitGrid);
            Controls.Add(radioButtonManual);
            Controls.Add(radioButtonAuto);
            Controls.Add(textBoxCols);
            Controls.Add(textBoxRows);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBoxRows;
        private TextBox textBoxCols;
        private RadioButton radioButtonAuto;
        private RadioButton radioButtonManual;
        private Button buttonInitGrid;
        private DataGridView dataGridViewMatrix;
        private GroupBox groupBox1;
        private RadioButton radioButtonByRows;
        private RadioButton radioButtonByCols;
        private Button buttonProcess;
        private ListBox listBoxResult;
        private Label labelStatus;
    }
}
