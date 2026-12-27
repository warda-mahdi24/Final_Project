namespace Final_Project
{
    partial class ConvertControl1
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.Lb = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmFrom = new System.Windows.Forms.ComboBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnExChange = new System.Windows.Forms.Button();
            this.cmTo = new System.Windows.Forms.ComboBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnAddFav = new System.Windows.Forms.Button();
            this.btnConv = new System.Windows.Forms.Button();
            this.lblExchangeRate = new System.Windows.Forms.Label();
            this.LbLatDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(325, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "تحويل العملات";
            // 
            // Lb
            // 
            this.Lb.AutoSize = true;
            this.Lb.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb.Location = new System.Drawing.Point(302, 77);
            this.Lb.Name = "Lb";
            this.Lb.Size = new System.Drawing.Size(131, 18);
            this.Lb.TabIndex = 1;
            this.Lb.Text = ":أحدث تاريخ للأسعار";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(326, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "من عملة ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(326, 246);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 19);
            this.label4.TabIndex = 3;
            this.label4.Text = "إلى عملة";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(326, 163);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 19);
            this.label5.TabIndex = 4;
            this.label5.Text = "المبلغ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(326, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 19);
            this.label6.TabIndex = 5;
            this.label6.Text = "المبلغ بعد التحويل ";
            // 
            // cmFrom
            // 
            this.cmFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmFrom.FormattingEnabled = true;
            this.cmFrom.Location = new System.Drawing.Point(96, 124);
            this.cmFrom.Name = "cmFrom";
            this.cmFrom.Size = new System.Drawing.Size(192, 21);
            this.cmFrom.TabIndex = 6;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(96, 165);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(192, 20);
            this.txtAmount.TabIndex = 7;
            this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount_KeyPress);
            // 
            // btnExChange
            // 
            this.btnExChange.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnExChange.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExChange.ForeColor = System.Drawing.Color.White;
            this.btnExChange.Location = new System.Drawing.Point(95, 204);
            this.btnExChange.Name = "btnExChange";
            this.btnExChange.Size = new System.Drawing.Size(193, 31);
            this.btnExChange.TabIndex = 8;
            this.btnExChange.Text = "تبديل العملات";
            this.btnExChange.UseVisualStyleBackColor = false;
            this.btnExChange.Click += new System.EventHandler(this.btnExChange_Click);
            // 
            // cmTo
            // 
            this.cmTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmTo.FormattingEnabled = true;
            this.cmTo.Location = new System.Drawing.Point(95, 248);
            this.cmTo.Name = "cmTo";
            this.cmTo.Size = new System.Drawing.Size(192, 21);
            this.cmTo.TabIndex = 9;
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.SystemColors.Window;
            this.txtResult.Location = new System.Drawing.Point(95, 297);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(192, 20);
            this.txtResult.TabIndex = 10;
            this.txtResult.TabStop = false;
            // 
            // btnAddFav
            // 
            this.btnAddFav.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnAddFav.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFav.ForeColor = System.Drawing.Color.White;
            this.btnAddFav.Location = new System.Drawing.Point(216, 335);
            this.btnAddFav.Name = "btnAddFav";
            this.btnAddFav.Size = new System.Drawing.Size(183, 27);
            this.btnAddFav.TabIndex = 11;
            this.btnAddFav.Text = "إضافة للمفضلة";
            this.btnAddFav.UseVisualStyleBackColor = false;
            this.btnAddFav.Click += new System.EventHandler(this.btnAddFav_Click);
            // 
            // btnConv
            // 
            this.btnConv.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnConv.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConv.ForeColor = System.Drawing.Color.White;
            this.btnConv.Location = new System.Drawing.Point(84, 335);
            this.btnConv.Name = "btnConv";
            this.btnConv.Size = new System.Drawing.Size(116, 27);
            this.btnConv.TabIndex = 12;
            this.btnConv.Text = "تحويل";
            this.btnConv.UseVisualStyleBackColor = false;
            this.btnConv.Click += new System.EventHandler(this.btnConv_Click);
            // 
            // lblExchangeRate
            // 
            this.lblExchangeRate.AutoSize = true;
            this.lblExchangeRate.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExchangeRate.Location = new System.Drawing.Point(107, 375);
            this.lblExchangeRate.Name = "lblExchangeRate";
            this.lblExchangeRate.Size = new System.Drawing.Size(75, 18);
            this.lblExchangeRate.TabIndex = 13;
            this.lblExchangeRate.Text = "1 USD = -";
            // 
            // LbLatDate
            // 
            this.LbLatDate.AutoSize = true;
            this.LbLatDate.Location = new System.Drawing.Point(213, 81);
            this.LbLatDate.Name = "LbLatDate";
            this.LbLatDate.Size = new System.Drawing.Size(0, 13);
            this.LbLatDate.TabIndex = 14;
            // 
            // ConvertControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.LbLatDate);
            this.Controls.Add(this.lblExchangeRate);
            this.Controls.Add(this.btnConv);
            this.Controls.Add(this.btnAddFav);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.cmTo);
            this.Controls.Add(this.btnExChange);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.cmFrom);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Lb);
            this.Controls.Add(this.label1);
            this.Name = "ConvertControl1";
            this.Size = new System.Drawing.Size(600, 521);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Lb;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmFrom;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnExChange;
        private System.Windows.Forms.ComboBox cmTo;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnAddFav;
        private System.Windows.Forms.Button btnConv;
        private System.Windows.Forms.Label lblExchangeRate;
        private System.Windows.Forms.Label LbLatDate;
    }
}
