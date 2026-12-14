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
            this.button_Resume = new AntdUI.Button();
            this.button_1Year = new AntdUI.Button();
            this.button_2Year = new AntdUI.Button();
            this.button_3Year = new AntdUI.Button();
            this.inputNumber_Days = new AntdUI.InputNumber();
            this.label_Display = new AntdUI.Label();
            this.label_Date = new AntdUI.Label();
            this.datePicker_PauseDate = new AntdUI.DatePicker();
            this.label_Driver = new AntdUI.Label();
            this.switch_Driver = new AntdUI.Switch();
            this.label_Status = new AntdUI.Label();
            this.label_Footer = new AntdUI.Label();
            this.checkBox_AutoRenew = new AntdUI.Checkbox();
            this.button_Backup = new AntdUI.Button();
            this.button_Restore = new AntdUI.Button();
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
            // label_Date
            // 
            this.label_Date.HandCursor = System.Windows.Forms.Cursors.Default;
            this.label_Date.Location = new System.Drawing.Point(13, 182);
            this.label_Date.Name = "label_Date";
            this.label_Date.Size = new System.Drawing.Size(74, 23);
            this.label_Date.TabIndex = 10;
            this.label_Date.Text = "或暂停到：";
            // 
            // datePicker_PauseDate
            // 
            this.datePicker_PauseDate.Format = "yyyy-MM-dd";
            this.datePicker_PauseDate.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.datePicker_PauseDate.Location = new System.Drawing.Point(90, 177);
            this.datePicker_PauseDate.Name = "datePicker_PauseDate";
            this.datePicker_PauseDate.Radius = 4;
            this.datePicker_PauseDate.Size = new System.Drawing.Size(328, 33);
            this.datePicker_PauseDate.TabIndex = 11;
            this.datePicker_PauseDate.ValueChanged += new AntdUI.DateTimeNEventHandler(this.datePicker_PauseDate_ValueChanged);
            // 
            // label_Driver
            // 
            this.label_Driver.HandCursor = System.Windows.Forms.Cursors.Default;
            this.label_Driver.Location = new System.Drawing.Point(13, 219);
            this.label_Driver.Name = "label_Driver";
            this.label_Driver.Size = new System.Drawing.Size(300, 23);
            this.label_Driver.TabIndex = 12;
            this.label_Driver.Text = "不通过 Windows 更新安装驱动";
            // 
            // switch_Driver
            // 
            this.switch_Driver.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.switch_Driver.Location = new System.Drawing.Point(374, 217);
            this.switch_Driver.Name = "switch_Driver";
            this.switch_Driver.Size = new System.Drawing.Size(44, 24);
            this.switch_Driver.TabIndex = 13;
            this.switch_Driver.CheckedChanged += new AntdUI.BoolEventHandler(this.switch_Driver_CheckedChanged);
            // 
            // label_Status
            // 
            this.label_Status.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.label_Status.HandCursor = System.Windows.Forms.Cursors.Default;
            this.label_Status.Location = new System.Drawing.Point(13, 248);
            this.label_Status.Name = "label_Status";
            this.label_Status.Size = new System.Drawing.Size(405, 70);
            this.label_Status.TabIndex = 14;
            this.label_Status.Text = "正在读取注册表…";
            this.label_Status.TextMultiLine = true;
            // 
            // button_Set
            // 
            this.button_Set.HandCursor = System.Windows.Forms.Cursors.Default;
            this.button_Set.Location = new System.Drawing.Point(13, 356);
            this.button_Set.Name = "button_Set";
            this.button_Set.Radius = 4;
            this.button_Set.Size = new System.Drawing.Size(262, 38);
            this.button_Set.TabIndex = 5;
            this.button_Set.Text = "一键修改";
            this.button_Set.Type = AntdUI.TTypeMini.Primary;
            this.button_Set.Click += new System.EventHandler(this.button_Set_Click);
            // 
            // button_Resume
            // 
            this.button_Resume.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.button_Resume.Location = new System.Drawing.Point(285, 356);
            this.button_Resume.Name = "button_Resume";
            this.button_Resume.Radius = 4;
            this.button_Resume.Size = new System.Drawing.Size(134, 38);
            this.button_Resume.TabIndex = 15;
            this.button_Resume.Text = "恢复更新";
            this.button_Resume.Click += new System.EventHandler(this.button_Resume_Click);
            // 
            // label_Footer
            // 
            this.label_Footer.Font = new System.Drawing.Font("微软雅黑", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_Footer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.label_Footer.HandCursor = System.Windows.Forms.Cursors.Default;
            this.label_Footer.Location = new System.Drawing.Point(13, 402);
            this.label_Footer.Name = "label_Footer";
            this.label_Footer.Size = new System.Drawing.Size(405, 46);
            this.label_Footer.TabIndex = 16;
            this.label_Footer.Text = "命令行：/days 730 ｜ /pause 2028-12-12 ｜ /resume ｜ /driver off\r\n　　　　/status ｜ /help ｜ /version ｜ /silent";
            this.label_Footer.TextMultiLine = true;
            // 
            // checkBox_AutoRenew
            // 
            this.checkBox_AutoRenew.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.checkBox_AutoRenew.Location = new System.Drawing.Point(13, 323);
            this.checkBox_AutoRenew.Name = "checkBox_AutoRenew";
            this.checkBox_AutoRenew.Size = new System.Drawing.Size(196, 26);
            this.checkBox_AutoRenew.TabIndex = 17;
            this.checkBox_AutoRenew.Text = "剩余 7 天内自动续期";
            this.checkBox_AutoRenew.CheckedChanged += new AntdUI.BoolEventHandler(this.checkBox_AutoRenew_CheckedChanged);
            // 
            // button_Backup
            // 
            this.button_Backup.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.button_Backup.Location = new System.Drawing.Point(221, 321);
            this.button_Backup.Name = "button_Backup";
            this.button_Backup.Radius = 4;
            this.button_Backup.Size = new System.Drawing.Size(90, 28);
            this.button_Backup.TabIndex = 18;
            this.button_Backup.Text = "备份";
            this.button_Backup.Click += new System.EventHandler(this.button_Backup_Click);
            // 
            // button_Restore
            // 
            this.button_Restore.HandCursor = System.Windows.Forms.Cursors.Hand;
            this.button_Restore.Location = new System.Drawing.Point(318, 321);
            this.button_Restore.Name = "button_Restore";
            this.button_Restore.Radius = 4;
            this.button_Restore.Size = new System.Drawing.Size(100, 28);
            this.button_Restore.TabIndex = 19;
            this.button_Restore.Text = "还原";
            this.button_Restore.Click += new System.EventHandler(this.button_Restore_Click);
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
            this.ClientSize = new System.Drawing.Size(430, 456);
            this.Controls.Add(this.label_Footer);
            this.Controls.Add(this.button_Restore);
            this.Controls.Add(this.button_Backup);
            this.Controls.Add(this.checkBox_AutoRenew);
            this.Controls.Add(this.button_Resume);
            this.Controls.Add(this.label_Status);
            this.Controls.Add(this.switch_Driver);
            this.Controls.Add(this.label_Driver);
            this.Controls.Add(this.datePicker_PauseDate);
            this.Controls.Add(this.label_Date);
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
        private AntdUI.Button button_Resume;
        private AntdUI.Button button_1Year;
        private AntdUI.Button button_2Year;
        private AntdUI.Button button_3Year;
        private AntdUI.InputNumber inputNumber_Days;
        private AntdUI.Label label_Display;
        private AntdUI.Label label_Date;
        private AntdUI.DatePicker datePicker_PauseDate;
        private AntdUI.Label label_Driver;
        private AntdUI.Switch switch_Driver;
        private AntdUI.Label label_Status;
        private AntdUI.Label label_Footer;
        private AntdUI.Checkbox checkBox_AutoRenew;
        private AntdUI.Button button_Backup;
        private AntdUI.Button button_Restore;
    }
}