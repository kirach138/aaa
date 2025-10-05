namespace grocerystore
{
    partial class Form2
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ntn = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ntt = new System.Windows.Forms.ComboBox();
            this.ntc = new System.Windows.Forms.NumericUpDown();
            this.ntbutt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ntc)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(13, 9);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Заполните поля:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(14, 87);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Наименование";
            // 
            // ntn
            // 
            this.ntn.Location = new System.Drawing.Point(191, 85);
            this.ntn.Name = "ntn";
            this.ntn.Size = new System.Drawing.Size(206, 22);
            this.ntn.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(14, 125);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Цена";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(14, 173);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "Вид";
            // 
            // ntt
            // 
            this.ntt.FormattingEnabled = true;
            this.ntt.Location = new System.Drawing.Point(191, 173);
            this.ntt.Name = "ntt";
            this.ntt.Size = new System.Drawing.Size(206, 24);
            this.ntt.TabIndex = 11;
            // 
            // ntc
            // 
            this.ntc.Location = new System.Drawing.Point(191, 126);
            this.ntc.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            131072});
            this.ntc.Name = "ntc";
            this.ntc.Size = new System.Drawing.Size(206, 22);
            this.ntc.TabIndex = 12;
            // 
            // ntbutt
            // 
            this.ntbutt.BackColor = System.Drawing.Color.White;
            this.ntbutt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ntbutt.Location = new System.Drawing.Point(278, 204);
            this.ntbutt.Margin = new System.Windows.Forms.Padding(4);
            this.ntbutt.Name = "ntbutt";
            this.ntbutt.Size = new System.Drawing.Size(119, 37);
            this.ntbutt.TabIndex = 13;
            this.ntbutt.Text = "Загрузить данные";
            this.ntbutt.UseVisualStyleBackColor = false;
            this.ntbutt.Click += new System.EventHandler(this.ntbutt_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(426, 297);
            this.Controls.Add(this.ntbutt);
            this.Controls.Add(this.ntc);
            this.Controls.Add(this.ntt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ntn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Name = "Form2";
            this.Text = "Оборудование";
            ((System.ComponentModel.ISupportInitialize)(this.ntc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.ComboBox ntt;
        private System.Windows.Forms.Button ntbutt;
        public System.Windows.Forms.TextBox ntn;
        public System.Windows.Forms.NumericUpDown ntc;
    }
}