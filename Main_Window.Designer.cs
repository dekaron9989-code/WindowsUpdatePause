namespace WindowsUpdatePause
{
    partial class Main_Window
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main_Window));
            this.pageHeader = new AntdUI.PageHeader();
            this.button_EULA = new AntdUI.Button();
            this.button_About = new AntdUI.Button();
            this.label_Days = new AntdUI.Label();
            this.label_Days2 = new AntdUI.Label();
            this.button_Set = new AntdUI.Button();
            this.button_1Year = new AntdUI.Button();
            this.button_2Year = new AntdUI.Button();
            this.button_3Year = new AntdUI.Button();
            this.inputNumber_Days = new AntdUI.InputNumber();
            this.label_Display = new AntdUI.Label();
            this.pageHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageHeader
            // 
            this.pageHeader.Controls.Add(this.button_EULA);
            this.pageHeader.Controls.Add(this.button_About);
            this.pageHeader.HandCursor = System.Windows.Forms.Cursors.Default;
            this.pageHeader.Location = new System.Drawing.Point(0, 0);
            this.pageHeader.MaximizeBox = false;
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.ShowButton = true;
            this.pageHeader.ShowIcon = true;
            this.pageHeader.Size = new System.Drawing.Size(430, 30);
            this.pageHeader.TabIndex = 0;
            this.pageHeader.Text = "Main_Window";
            // 
            // button_EULA
            // 
            this.button_EULA.HandCursor = System.Windows.Forms.Cursors.Default;
            this.button_EULA.Icon = global::WindowsUpdatePause.Properties.Resources.MaterialSymbolsContractRounded;
            this.button_EULA.Location = new System.Drawing.Point(265, 0);
            this.button_EULA.Name = "button_EULA";
            this.button_EULA.Radius = 4;
            this.button_EULA.Size = new System.Drawing.Size(30, 30);
            this.button_EULA.TabIndex = 1;
            this.button_EULA.Click += new System.EventHandler(this.button_EULA_Click);
            // 
            // button_About
            // 
            this.button_About.HandCursor = System.Windows.Forms.Cursors.Default;
            this.button_About.Icon = global::WindowsUpdatePause.Properties.Resources.IxAbout;
            this.button_About.Location = new System.Drawing.Point(301, 0);
            this.button_About.Name = "button_About";
            this.button_About.Radius = 4;
            this.button_About.Size = new System.Drawing.Size(30, 30);
            this.button_About.TabIndex = 0;
            this.button_About.Click += new System.EventHandler(this.button_About_Click);
            // 
            // label_Days
            // 
            this.label_Days.HandCursor = System.Windows.Forms.Cursors.Default;
            this.label_Days.Location = new System.Drawing.Point(13, 103);
            this.label_Days.Name = "label_Days";
            this.label_Days.Size = new System.Drawing.Size(94, 23);
            this.label_Days.TabIndex = 2;
            this.label_Days.Text = "更新暂停天数：";
            // 
            // label_Days2
            // 
            this.label_Days2.HandCursor = System.Windows.Forms.Cursors.Default;
            this.label_Days2.Location = new System.Drawing.Point(397, 103);
            this.label_Days2.Name = "label_Days2";
            this.label_Days2.Size = new System.Drawing.Size(21, 23);
            this.label_Days2.TabIndex = 4;
            this.label_Days2.Text = "天";
            // 
            // button_1Year
            // 
            this.button_1Year.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.button_1Year.Location = new System.Drawing.Point(13, 140);
            this.button_1Year.Name = "button_1Year";
            this.button_1Year.Radius = 4;
            this.button_1Year.Size = new System.Drawing.Size(132, 34);
            this.button_1Year.TabIndex = 7;
            this.button_1Year.Text = "1 年（365 天）";
            this.button_1Year.Click += new System.EventHandler(this.button_Preset_Click);
            // 
            // button_2Year
            // 
            this.button_2Year.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.button_2Year.Location = new System.Drawing.Point(150, 140);
            this.button_2Year.Name = "button_2Year";
            this.button_2Year.Radius = 4;
            this.button_2Year.Size = new System.Drawing.Size(132, 34);
            this.button_2Year.TabIndex = 8;
            this.button_2Year.Text = "2 年（730 天）";
            this.button_2Year.Click += new System.EventHandler(this.button_Preset_Click);
            // 
            // button_3Year
            // 
            this.button_3Year.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.button_3Year.Location = new System.Drawing.Point(287, 140);
            this.button_3Year.Name = "button_3Year";
            this.button_3Year.Radius = 4;
            this.button_3Year.Size = new System.Drawing.Size(132, 34);
            this.button_3Year.TabIndex = 9;
            this.button_3Year.Text = "3 年（1095 天）";
            this.button_3Year.Click += new System.EventHandler(this.button_Preset_Click);
            // 
            // button_Set
            // 
            this.button_Set.HandCursor = System.Windows.Forms.Cursors.Default;
            this.button_Set.Location = new System.Drawing.Point(13, 182);
            this.button_Set.Name = "button_Set";
            this.button_Set.Radius = 4;
            this.button_Set.Size = new System.Drawing.Size(406, 38);
            this.button_Set.TabIndex = 5;
            this.button_Set.Text = "一键修改";
            this.button_Set.Type = AntdUI.TTypeMini.Primary;
            this.button_Set.Click += new System.EventHandler(this.button_Set_Click);
            // 
            // inputNumber_Days
            // 
            this.inputNumber_Days.HandCursor = System.Windows.Forms.Cursors.Default;
            this.inputNumber_Days.Location = new System.Drawing.Point(96, 98);
            this.inputNumber_Days.Name = "inputNumber_Days";
            this.inputNumber_Days.Radius = 4;
            this.inputNumber_Days.Size = new System.Drawing.Size(291, 33);
            this.inputNumber_Days.TabIndex = 6;
            this.inputNumber_Days.Text = "0";
            this.inputNumber_Days.ValueChanged += new AntdUI.DecimalEventHandler(this.inputNumber_Days_ValueChanged);
            // 
            // label_Display
            // 
            this.label_Display.BackColor = System.Drawing.Color.White;
            this.label_Display.Font = new System.Drawing.Font("微软雅黑", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_Display.ForeColor = System.Drawing.Color.White;
            this.label_Display.Location = new System.Drawing.Point(12, 36);
            this.label_Display.Name = "label_Display";
            this.label_Display.Shadow = 20;
            this.label_Display.ShadowColor = System.Drawing.Color.Black;
            this.label_Display.ShadowOpacity = 0.5F;
            this.label_Display.Size = new System.Drawing.Size(406, 61);
            this.label_Display.TabIndex = 0;
            this.label_Display.Text = "Unknown";
            this.label_Display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Main_Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 234);
            this.Controls.Add(this.button_3Year);
            this.Controls.Add(this.button_2Year);
            this.Controls.Add(this.button_1Year);
            this.Controls.Add(this.label_Display);
            this.Controls.Add(this.inputNumber_Days);
            this.Controls.Add(this.button_Set);
            this.Controls.Add(this.label_Days);
            this.Controls.Add(this.pageHeader);
            this.Controls.Add(this.label_Days2);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Main_Window";
            this.Resizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main_Window";
            this.Load += new System.EventHandler(this.Main_Window_Load);
            this.pageHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private AntdUI.Button button_About;
        private AntdUI.Button button_EULA;
        private AntdUI.Label label_Days;
        private AntdUI.Label label_Days2;
        private AntdUI.Button button_Set;
        private AntdUI.Button button_1Year;
        private AntdUI.Button button_2Year;
        private AntdUI.Button button_3Year;
        private AntdUI.InputNumber inputNumber_Days;
        private AntdUI.Label label_Display;
    }
}
