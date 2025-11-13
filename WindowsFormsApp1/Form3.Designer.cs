namespace WindowsFormsApp1
{
    partial class Form3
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabMaterials = new System.Windows.Forms.TabPage();
            this.dgvMaterials = new System.Windows.Forms.DataGridView();
            this.btnLoadMaterials = new System.Windows.Forms.Button();
            this.comboProducts = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabCalc = new System.Windows.Forms.TabPage();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnCalc = new System.Windows.Forms.Button();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.txtParam2 = new System.Windows.Forms.TextBox();
            this.txtParam1 = new System.Windows.Forms.TextBox();
            this.numCount = new System.Windows.Forms.NumericUpDown();
            this.comboMaterialType = new System.Windows.Forms.ComboBox();
            this.comboProductType = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabMaterials.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterials)).BeginInit();
            this.tabCalc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(89)))), ((int)(((byte)(57)))));
            this.panelTop.Controls.Add(this.labelTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 70);
            this.panelTop.TabIndex = 1;
            // 
            // labelTitle
            // 
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTitle.Font = new System.Drawing.Font("Gabriola", 20.25F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(0, 0);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(1000, 70);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Калькулятор материалов";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabMaterials);
            this.tabControl1.Controls.Add(this.tabCalc);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.tabControl1.Location = new System.Drawing.Point(0, 70);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1000, 485);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // tabMaterials
            // 
            this.tabMaterials.BackColor = System.Drawing.Color.White;
            this.tabMaterials.Controls.Add(this.dgvMaterials);
            this.tabMaterials.Controls.Add(this.btnLoadMaterials);
            this.tabMaterials.Controls.Add(this.comboProducts);
            this.tabMaterials.Controls.Add(this.label1);
            this.tabMaterials.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabMaterials.Location = new System.Drawing.Point(4, 44);
            this.tabMaterials.Name = "tabMaterials";
            this.tabMaterials.Padding = new System.Windows.Forms.Padding(20);
            this.tabMaterials.Size = new System.Drawing.Size(992, 437);
            this.tabMaterials.TabIndex = 0;
            this.tabMaterials.Text = "Список материалов";
            // 
            // dgvMaterials
            // 
            this.dgvMaterials.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMaterials.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaterials.Location = new System.Drawing.Point(20, 80);
            this.dgvMaterials.Name = "dgvMaterials";
            this.dgvMaterials.Size = new System.Drawing.Size(940, 320);
            this.dgvMaterials.TabIndex = 0;
            // 
            // btnLoadMaterials
            // 
            this.btnLoadMaterials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(217)))), ((int)(((byte)(178)))));
            this.btnLoadMaterials.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.btnLoadMaterials.Location = new System.Drawing.Point(378, 25);
            this.btnLoadMaterials.Name = "btnLoadMaterials";
            this.btnLoadMaterials.Size = new System.Drawing.Size(150, 43);
            this.btnLoadMaterials.TabIndex = 1;
            this.btnLoadMaterials.Text = "Загрузить";
            this.btnLoadMaterials.UseVisualStyleBackColor = false;
            this.btnLoadMaterials.Click += new System.EventHandler(this.btnLoadMaterials_Click);
            // 
            // comboProducts
            // 
            this.comboProducts.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.comboProducts.Location = new System.Drawing.Point(139, 25);
            this.comboProducts.Name = "comboProducts";
            this.comboProducts.Size = new System.Drawing.Size(220, 43);
            this.comboProducts.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.label1.Location = new System.Drawing.Point(23, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 39);
            this.label1.TabIndex = 3;
            this.label1.Text = "Продукция:";
            // 
            // tabCalc
            // 
            this.tabCalc.BackColor = System.Drawing.Color.White;
            this.tabCalc.Controls.Add(this.lblResult);
            this.tabCalc.Controls.Add(this.btnCalc);
            this.tabCalc.Controls.Add(this.txtStock);
            this.tabCalc.Controls.Add(this.txtParam2);
            this.tabCalc.Controls.Add(this.txtParam1);
            this.tabCalc.Controls.Add(this.numCount);
            this.tabCalc.Controls.Add(this.comboMaterialType);
            this.tabCalc.Controls.Add(this.comboProductType);
            this.tabCalc.Controls.Add(this.label7);
            this.tabCalc.Controls.Add(this.label6);
            this.tabCalc.Controls.Add(this.label5);
            this.tabCalc.Controls.Add(this.label4);
            this.tabCalc.Controls.Add(this.label3);
            this.tabCalc.Controls.Add(this.label2);
            this.tabCalc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabCalc.Location = new System.Drawing.Point(4, 44);
            this.tabCalc.Name = "tabCalc";
            this.tabCalc.Padding = new System.Windows.Forms.Padding(20);
            this.tabCalc.Size = new System.Drawing.Size(992, 437);
            this.tabCalc.TabIndex = 1;
            this.tabCalc.Text = "Расчет материалов";
            // 
            // lblResult
            // 
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(32, 387);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(800, 30);
            this.lblResult.TabIndex = 0;
            // 
            // btnCalc
            // 
            this.btnCalc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(217)))), ((int)(((byte)(178)))));
            this.btnCalc.Location = new System.Drawing.Point(180, 333);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(160, 35);
            this.btnCalc.TabIndex = 1;
            this.btnCalc.Text = "Рассчитать";
            this.btnCalc.UseVisualStyleBackColor = false;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // txtStock
            // 
            this.txtStock.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.txtStock.Location = new System.Drawing.Point(511, 195);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(120, 40);
            this.txtStock.TabIndex = 2;
            // 
            // txtParam2
            // 
            this.txtParam2.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.txtParam2.Location = new System.Drawing.Point(180, 253);
            this.txtParam2.Name = "txtParam2";
            this.txtParam2.Size = new System.Drawing.Size(120, 40);
            this.txtParam2.TabIndex = 3;
            // 
            // txtParam1
            // 
            this.txtParam1.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.txtParam1.Location = new System.Drawing.Point(180, 196);
            this.txtParam1.Name = "txtParam1";
            this.txtParam1.Size = new System.Drawing.Size(120, 40);
            this.txtParam1.TabIndex = 4;
            // 
            // numCount
            // 
            this.numCount.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.numCount.Location = new System.Drawing.Point(180, 140);
            this.numCount.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numCount.Name = "numCount";
            this.numCount.Size = new System.Drawing.Size(120, 40);
            this.numCount.TabIndex = 5;
            // 
            // comboMaterialType
            // 
            this.comboMaterialType.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.comboMaterialType.Location = new System.Drawing.Point(180, 84);
            this.comboMaterialType.Name = "comboMaterialType";
            this.comboMaterialType.Size = new System.Drawing.Size(220, 43);
            this.comboMaterialType.TabIndex = 6;
            // 
            // comboProductType
            // 
            this.comboProductType.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.comboProductType.Location = new System.Drawing.Point(180, 27);
            this.comboProductType.Name = "comboProductType";
            this.comboProductType.Size = new System.Drawing.Size(220, 43);
            this.comboProductType.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.label7.Location = new System.Drawing.Point(361, 196);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 30);
            this.label7.TabIndex = 8;
            this.label7.Text = "Остаток на складе:";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.label6.Location = new System.Drawing.Point(30, 253);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 31);
            this.label6.TabIndex = 9;
            this.label6.Text = "Параметр 2:";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.label5.Location = new System.Drawing.Point(30, 195);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 30);
            this.label5.TabIndex = 10;
            this.label5.Text = "Параметр 1:";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.label4.Location = new System.Drawing.Point(30, 140);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 40);
            this.label4.TabIndex = 11;
            this.label4.Text = "Количество:";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.label3.Location = new System.Drawing.Point(30, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 27);
            this.label3.TabIndex = 12;
            this.label3.Text = "Тип материала:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Gabriola", 14.25F);
            this.label2.Location = new System.Drawing.Point(30, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 30);
            this.label2.TabIndex = 13;
            this.label2.Text = "Тип продукции:";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(217)))), ((int)(((byte)(178)))));
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClose.Font = new System.Drawing.Font("Gabriola", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.Location = new System.Drawing.Point(0, 555);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(1000, 45);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.btnClose);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Калькулятор материалов";
            this.panelTop.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabMaterials.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterials)).EndInit();
            this.tabCalc.ResumeLayout(false);
            this.tabCalc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabMaterials;
        private System.Windows.Forms.TabPage tabCalc;
        private System.Windows.Forms.DataGridView dgvMaterials;
        private System.Windows.Forms.Button btnLoadMaterials;
        private System.Windows.Forms.ComboBox comboProducts;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.ComboBox comboProductType;
        private System.Windows.Forms.ComboBox comboMaterialType;
        private System.Windows.Forms.NumericUpDown numCount;
        private System.Windows.Forms.TextBox txtParam1;
        private System.Windows.Forms.TextBox txtParam2;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnClose;
    }
}

