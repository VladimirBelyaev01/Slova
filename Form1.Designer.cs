namespace Slova
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelPr = new System.Windows.Forms.Label();
            this.labelNepr = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox = new System.Windows.Forms.TextBox();
            this.labelinst = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelPr
            // 
            this.labelPr.AutoSize = true;
            this.labelPr.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPr.Location = new System.Drawing.Point(12, 19);
            this.labelPr.Name = "labelPr";
            this.labelPr.Size = new System.Drawing.Size(166, 18);
            this.labelPr.TabIndex = 0;
            this.labelPr.Text = "Правильных слов:0 ";
            this.labelPr.Click += new System.EventHandler(this.labelPr_Click);
            // 
            // labelNepr
            // 
            this.labelNepr.AutoSize = true;
            this.labelNepr.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelNepr.Location = new System.Drawing.Point(311, 19);
            this.labelNepr.Name = "labelNepr";
            this.labelNepr.Size = new System.Drawing.Size(184, 18);
            this.labelNepr.TabIndex = 1;
            this.labelNepr.Text = "Неправильных слов:0 ";
            this.labelNepr.Click += new System.EventHandler(this.labelNepr_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(250, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Слово";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox
            // 
            this.textBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox.Location = new System.Drawing.Point(155, 183);
            this.textBox.Name = "textBox";
            this.textBox.Size = new System.Drawing.Size(300, 26);
            this.textBox.TabIndex = 4;
            this.textBox.TextChanged += new System.EventHandler(this.textBox_TextChanged);
            // 
            // labelinst
            // 
            this.labelinst.AutoSize = true;
            this.labelinst.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelinst.Location = new System.Drawing.Point(171, 229);
            this.labelinst.Name = "labelinst";
            this.labelinst.Size = new System.Drawing.Size(266, 16);
            this.labelinst.TabIndex = 5;
            this.labelinst.Text = "Нажмите Enter чтобы ввести слово";
            this.labelinst.Click += new System.EventHandler(this.labelinst_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelinst);
            this.Controls.Add(this.textBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelNepr);
            this.Controls.Add(this.labelPr);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelPr;
        private System.Windows.Forms.Label labelNepr;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox;
        private System.Windows.Forms.Label labelinst;
    }
}

