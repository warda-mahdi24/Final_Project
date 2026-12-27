namespace Final_Project
{
    partial class MainForm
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
            this.PlSidebar = new System.Windows.Forms.Panel();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.btnHisAnalysis = new System.Windows.Forms.Button();
            this.btnFavourites = new System.Windows.Forms.Button();
            this.btnCurConvert = new System.Windows.Forms.Button();
            this.btnExRates = new System.Windows.Forms.Button();
            this.btnMain = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.PlCont = new System.Windows.Forms.Panel();
            this.PlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // PlSidebar
            // 
            this.PlSidebar.BackColor = System.Drawing.Color.DarkBlue;
            this.PlSidebar.Controls.Add(this.btnSignOut);
            this.PlSidebar.Controls.Add(this.btnHisAnalysis);
            this.PlSidebar.Controls.Add(this.btnFavourites);
            this.PlSidebar.Controls.Add(this.btnCurConvert);
            this.PlSidebar.Controls.Add(this.btnExRates);
            this.PlSidebar.Controls.Add(this.btnMain);
            this.PlSidebar.Controls.Add(this.btnMenu);
            this.PlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.PlSidebar.Location = new System.Drawing.Point(0, 0);
            this.PlSidebar.Name = "PlSidebar";
            this.PlSidebar.Size = new System.Drawing.Size(200, 450);
            this.PlSidebar.TabIndex = 0;
            // 
            // btnSignOut
            // 
            this.btnSignOut.FlatAppearance.BorderSize = 0;
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.White;
            this.btnSignOut.Location = new System.Drawing.Point(38, 288);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(159, 47);
            this.btnSignOut.TabIndex = 6;
            this.btnSignOut.Text = "تسجيل الخروج";
            this.btnSignOut.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnSignOut.UseVisualStyleBackColor = true;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // btnHisAnalysis
            // 
            this.btnHisAnalysis.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHisAnalysis.FlatAppearance.BorderSize = 0;
            this.btnHisAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHisAnalysis.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHisAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnHisAnalysis.Location = new System.Drawing.Point(0, 235);
            this.btnHisAnalysis.Name = "btnHisAnalysis";
            this.btnHisAnalysis.Size = new System.Drawing.Size(200, 47);
            this.btnHisAnalysis.TabIndex = 5;
            this.btnHisAnalysis.Text = "التحليل التاريخي";
            this.btnHisAnalysis.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnHisAnalysis.UseVisualStyleBackColor = true;
            this.btnHisAnalysis.Click += new System.EventHandler(this.btnHisAnalysis_Click);
            // 
            // btnFavourites
            // 
            this.btnFavourites.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFavourites.FlatAppearance.BorderSize = 0;
            this.btnFavourites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavourites.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFavourites.ForeColor = System.Drawing.Color.White;
            this.btnFavourites.Location = new System.Drawing.Point(0, 188);
            this.btnFavourites.Name = "btnFavourites";
            this.btnFavourites.Size = new System.Drawing.Size(200, 47);
            this.btnFavourites.TabIndex = 4;
            this.btnFavourites.Text = "المفضلة";
            this.btnFavourites.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnFavourites.UseVisualStyleBackColor = true;
            this.btnFavourites.Click += new System.EventHandler(this.btnFavourites_Click);
            // 
            // btnCurConvert
            // 
            this.btnCurConvert.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCurConvert.FlatAppearance.BorderSize = 0;
            this.btnCurConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurConvert.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCurConvert.ForeColor = System.Drawing.Color.White;
            this.btnCurConvert.Location = new System.Drawing.Point(0, 141);
            this.btnCurConvert.Name = "btnCurConvert";
            this.btnCurConvert.Size = new System.Drawing.Size(200, 47);
            this.btnCurConvert.TabIndex = 3;
            this.btnCurConvert.Text = "تحويل العملات";
            this.btnCurConvert.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnCurConvert.UseVisualStyleBackColor = true;
            this.btnCurConvert.Click += new System.EventHandler(this.btnCurConvert_Click);
            // 
            // btnExRates
            // 
            this.btnExRates.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnExRates.FlatAppearance.BorderSize = 0;
            this.btnExRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExRates.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExRates.ForeColor = System.Drawing.Color.White;
            this.btnExRates.Location = new System.Drawing.Point(0, 94);
            this.btnExRates.Name = "btnExRates";
            this.btnExRates.Size = new System.Drawing.Size(200, 47);
            this.btnExRates.TabIndex = 2;
            this.btnExRates.Text = "أسعار العملات";
            this.btnExRates.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnExRates.UseVisualStyleBackColor = true;
            this.btnExRates.Click += new System.EventHandler(this.btnExRates_Click);
            // 
            // btnMain
            // 
            this.btnMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMain.FlatAppearance.BorderSize = 0;
            this.btnMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMain.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMain.ForeColor = System.Drawing.Color.White;
            this.btnMain.Location = new System.Drawing.Point(0, 47);
            this.btnMain.Name = "btnMain";
            this.btnMain.Size = new System.Drawing.Size(200, 47);
            this.btnMain.TabIndex = 1;
            this.btnMain.Text = "الرئيسية";
            this.btnMain.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnMain.UseVisualStyleBackColor = true;
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.Location = new System.Drawing.Point(0, 0);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(200, 47);
            this.btnMenu.TabIndex = 0;
            this.btnMenu.Text = "القائمة";
            this.btnMenu.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // PlCont
            // 
            this.PlCont.BackColor = System.Drawing.Color.LightGray;
            this.PlCont.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PlCont.Location = new System.Drawing.Point(200, 0);
            this.PlCont.Name = "PlCont";
            this.PlCont.Size = new System.Drawing.Size(600, 450);
            this.PlCont.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.PlCont);
            this.Controls.Add(this.PlSidebar);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.PlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PlSidebar;
        private System.Windows.Forms.Panel PlCont;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Button btnHisAnalysis;
        private System.Windows.Forms.Button btnFavourites;
        private System.Windows.Forms.Button btnCurConvert;
        private System.Windows.Forms.Button btnExRates;
        private System.Windows.Forms.Button btnMain;
    }
}

