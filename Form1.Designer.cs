namespace grocerystore
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.btnLoadData = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.c1 = new System.Windows.Forms.ComboBox();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.tbdel = new System.Windows.Forms.Button();
            this.buttonadd = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.res6 = new System.Windows.Forms.DataGridView();
            this.Thingname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TT = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.TCC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindingSource_thing = new System.Windows.Forms.BindingSource(this.components);
            this.button2 = new System.Windows.Forms.Button();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.cblinq = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tlinq = new System.Windows.Forms.DataGridView();
            this.blinq = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.res6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource_thing)).BeginInit();
            this.tabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tlinq)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvResults
            // 
            this.dgvResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvResults.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Location = new System.Drawing.Point(7, 103);
            this.dgvResults.Margin = new System.Windows.Forms.Padding(4);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.RowHeadersWidth = 51;
            this.dgvResults.Size = new System.Drawing.Size(822, 394);
            this.dgvResults.TabIndex = 0;
            // 
            // btnLoadData
            // 
            this.btnLoadData.BackColor = System.Drawing.Color.White;
            this.btnLoadData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnLoadData.Location = new System.Drawing.Point(699, 58);
            this.btnLoadData.Margin = new System.Windows.Forms.Padding(4);
            this.btnLoadData.Name = "btnLoadData";
            this.btnLoadData.Size = new System.Drawing.Size(119, 37);
            this.btnLoadData.TabIndex = 1;
            this.btnLoadData.Text = "Загрузить данные";
            this.btnLoadData.UseVisualStyleBackColor = false;
            this.btnLoadData.Click += new System.EventHandler(this.buttonReport2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(4, 4);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(570, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Вывод списка аудиторий конкретного вида и вместимости:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Controls.Add(this.tabPage7);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(844, 533);
            this.tabControl1.TabIndex = 5;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.numericUpDown1);
            this.tabPage1.Controls.Add(this.c1);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.dgvResults);
            this.tabPage1.Controls.Add(this.btnLoadData);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(836, 504);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(305, 43);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 20);
            this.label8.TabIndex = 12;
            this.label8.Text = "Вместимость";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(7, 43);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 20);
            this.label1.TabIndex = 11;
            this.label1.Text = "Вид";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(309, 68);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(277, 22);
            this.numericUpDown1.TabIndex = 6;
            // 
            // c1
            // 
            this.c1.FormattingEnabled = true;
            this.c1.Location = new System.Drawing.Point(7, 66);
            this.c1.Name = "c1";
            this.c1.Size = new System.Drawing.Size(296, 24);
            this.c1.TabIndex = 5;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.tbdel);
            this.tabPage6.Controls.Add(this.buttonadd);
            this.tabPage6.Controls.Add(this.label6);
            this.tabPage6.Controls.Add(this.res6);
            this.tabPage6.Controls.Add(this.button2);
            this.tabPage6.Location = new System.Drawing.Point(4, 25);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(836, 504);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "6";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // tbdel
            // 
            this.tbdel.BackColor = System.Drawing.Color.White;
            this.tbdel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbdel.Location = new System.Drawing.Point(198, 51);
            this.tbdel.Margin = new System.Windows.Forms.Padding(4);
            this.tbdel.Name = "tbdel";
            this.tbdel.Size = new System.Drawing.Size(119, 37);
            this.tbdel.TabIndex = 15;
            this.tbdel.Text = "Удалить";
            this.tbdel.UseVisualStyleBackColor = false;
            this.tbdel.Click += new System.EventHandler(this.tbdel_Click);
            // 
            // buttonadd
            // 
            this.buttonadd.BackColor = System.Drawing.Color.White;
            this.buttonadd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonadd.Location = new System.Drawing.Point(9, 51);
            this.buttonadd.Margin = new System.Windows.Forms.Padding(4);
            this.buttonadd.Name = "buttonadd";
            this.buttonadd.Size = new System.Drawing.Size(119, 37);
            this.buttonadd.TabIndex = 14;
            this.buttonadd.Text = "Добавить";
            this.buttonadd.UseVisualStyleBackColor = false;
            this.buttonadd.Click += new System.EventHandler(this.buttonadd_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(6, 4);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(151, 25);
            this.label6.TabIndex = 13;
            this.label6.Text = "Оборудование:";
            // 
            // res6
            // 
            this.res6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.res6.AutoGenerateColumns = false;
            this.res6.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.res6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.res6.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Thingname,
            this.TT,
            this.TCC});
            this.res6.DataSource = this.bindingSource_thing;
            this.res6.Location = new System.Drawing.Point(9, 96);
            this.res6.Margin = new System.Windows.Forms.Padding(4);
            this.res6.Name = "res6";
            this.res6.RowHeadersWidth = 51;
            this.res6.Size = new System.Drawing.Size(822, 404);
            this.res6.TabIndex = 10;
            // 
            // Thingname
            // 
            this.Thingname.DataPropertyName = "Name";
            this.Thingname.HeaderText = "Наименование";
            this.Thingname.MinimumWidth = 6;
            this.Thingname.Name = "Thingname";
            this.Thingname.Width = 125;
            // 
            // TT
            // 
            this.TT.DataPropertyName = "ID_of_thing_type";
            this.TT.HeaderText = "Вид";
            this.TT.MinimumWidth = 6;
            this.TT.Name = "TT";
            this.TT.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.TT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.TT.Width = 125;
            // 
            // TCC
            // 
            this.TCC.DataPropertyName = "Cost";
            this.TCC.HeaderText = "Цена";
            this.TCC.MinimumWidth = 6;
            this.TCC.Name = "TCC";
            this.TCC.Width = 125;
            // 
            // bindingSource_thing
            // 
            this.bindingSource_thing.DataSource = typeof(grocerystore.Classesdb.Thing);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(372, 51);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(119, 37);
            this.button2.TabIndex = 11;
            this.button2.Text = "Сохранить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.cblinq);
            this.tabPage7.Controls.Add(this.label9);
            this.tabPage7.Controls.Add(this.tlinq);
            this.tabPage7.Controls.Add(this.blinq);
            this.tabPage7.Location = new System.Drawing.Point(4, 25);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Size = new System.Drawing.Size(836, 504);
            this.tabPage7.TabIndex = 6;
            this.tabPage7.Text = "7";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // cblinq
            // 
            this.cblinq.FormattingEnabled = true;
            this.cblinq.Location = new System.Drawing.Point(11, 61);
            this.cblinq.Name = "cblinq";
            this.cblinq.Size = new System.Drawing.Size(589, 24);
            this.cblinq.TabIndex = 14;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(6, 4);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(343, 25);
            this.label9.TabIndex = 13;
            this.label9.Text = "Группировка оборудования по виду:";
            // 
            // tlinq
            // 
            this.tlinq.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlinq.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.tlinq.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tlinq.Location = new System.Drawing.Point(9, 96);
            this.tlinq.Margin = new System.Windows.Forms.Padding(4);
            this.tlinq.Name = "tlinq";
            this.tlinq.RowHeadersWidth = 51;
            this.tlinq.Size = new System.Drawing.Size(822, 404);
            this.tlinq.TabIndex = 10;
            // 
            // blinq
            // 
            this.blinq.BackColor = System.Drawing.Color.White;
            this.blinq.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.blinq.Location = new System.Drawing.Point(607, 53);
            this.blinq.Margin = new System.Windows.Forms.Padding(4);
            this.blinq.Name = "blinq";
            this.blinq.Size = new System.Drawing.Size(119, 37);
            this.blinq.TabIndex = 11;
            this.blinq.Text = "Загрузить данные";
            this.blinq.UseVisualStyleBackColor = false;
            this.blinq.Click += new System.EventHandler(this.blinq_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(868, 548);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Аудиторный фонд университета";
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.res6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource_thing)).EndInit();
            this.tabPage7.ResumeLayout(false);
            this.tabPage7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tlinq)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Button btnLoadData;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView res6;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.BindingSource bindingSource_thing;
        private System.Windows.Forms.DataGridViewComboBoxColumn iDofthingtypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn equipmentDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Thingname;
        private System.Windows.Forms.DataGridViewComboBoxColumn TT;
        private System.Windows.Forms.DataGridViewTextBoxColumn TCC;
        private System.Windows.Forms.Button buttonadd;
        private System.Windows.Forms.Button tbdel;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.ComboBox c1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView tlinq;
        private System.Windows.Forms.Button blinq;
        private System.Windows.Forms.ComboBox cblinq;
    }
}