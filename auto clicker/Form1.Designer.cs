namespace auto_clicker
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            
            // Main Panel
            this.panelMain = new System.Windows.Forms.Panel();
            
            // Title Label
            this.lblTitle = new System.Windows.Forms.Label();
            
            // Status Label
            this.lblStatus = new System.Windows.Forms.Label();
            
            // Click Count Label
            this.lblClickCount = new System.Windows.Forms.Label();
            
            // Interval GroupBox
            this.grpInterval = new System.Windows.Forms.GroupBox();
            this.lblHours = new System.Windows.Forms.Label();
            this.lblMinutes = new System.Windows.Forms.Label();
            this.lblSeconds = new System.Windows.Forms.Label();
            this.lblMilliseconds = new System.Windows.Forms.Label();
            this.numHours = new System.Windows.Forms.NumericUpDown();
            this.numMinutes = new System.Windows.Forms.NumericUpDown();
            this.numSeconds = new System.Windows.Forms.NumericUpDown();
            this.numMilliseconds = new System.Windows.Forms.NumericUpDown();
            
            // Click Type GroupBox
            this.grpClickType = new System.Windows.Forms.GroupBox();
            this.rbLeftClick = new System.Windows.Forms.RadioButton();
            this.rbRightClick = new System.Windows.Forms.RadioButton();
            
            // Buttons
            this.btnStart = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            
            // Hotkey Label
            this.lblHotkey = new System.Windows.Forms.Label();
            
            // Suspend Layout
            this.panelMain.SuspendLayout();
            this.grpInterval.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeconds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMilliseconds)).BeginInit();
            this.grpClickType.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(30, 30, 46);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.lblStatus);
            this.panelMain.Controls.Add(this.lblClickCount);
            this.panelMain.Controls.Add(this.grpInterval);
            this.panelMain.Controls.Add(this.grpClickType);
            this.panelMain.Controls.Add(this.btnStart);
            this.panelMain.Controls.Add(this.btnReset);
            this.panelMain.Controls.Add(this.lblHotkey);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(400, 450);
            this.panelMain.TabIndex = 0;
            
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(203, 166, 247);
            this.lblTitle.Location = new System.Drawing.Point(90, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(210, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "⚡ Auto Clicker";
            
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(138, 65);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(130, 21);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Status: STOPPED";
            
            // 
            // lblClickCount
            // 
            this.lblClickCount.AutoSize = true;
            this.lblClickCount.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblClickCount.ForeColor = System.Drawing.Color.FromArgb(166, 227, 161);
            this.lblClickCount.Location = new System.Drawing.Point(165, 90);
            this.lblClickCount.Name = "lblClickCount";
            this.lblClickCount.Size = new System.Drawing.Size(60, 20);
            this.lblClickCount.TabIndex = 2;
            this.lblClickCount.Text = "Clicks: 0";
            
            // 
            // grpInterval
            // 
            this.grpInterval.Controls.Add(this.lblHours);
            this.grpInterval.Controls.Add(this.numHours);
            this.grpInterval.Controls.Add(this.lblMinutes);
            this.grpInterval.Controls.Add(this.numMinutes);
            this.grpInterval.Controls.Add(this.lblSeconds);
            this.grpInterval.Controls.Add(this.numSeconds);
            this.grpInterval.Controls.Add(this.lblMilliseconds);
            this.grpInterval.Controls.Add(this.numMilliseconds);
            this.grpInterval.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpInterval.ForeColor = System.Drawing.Color.FromArgb(205, 214, 244);
            this.grpInterval.Location = new System.Drawing.Point(25, 125);
            this.grpInterval.Name = "grpInterval";
            this.grpInterval.Size = new System.Drawing.Size(350, 100);
            this.grpInterval.TabIndex = 3;
            this.grpInterval.TabStop = false;
            this.grpInterval.Text = "Click Interval";
            
            // 
            // lblHours
            // 
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new System.Drawing.Point(15, 30);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(46, 19);
            this.lblHours.TabIndex = 0;
            this.lblHours.Text = "Hours";
            
            // 
            // numHours
            // 
            this.numHours.BackColor = System.Drawing.Color.FromArgb(49, 50, 68);
            this.numHours.ForeColor = System.Drawing.Color.FromArgb(205, 214, 244);
            this.numHours.Location = new System.Drawing.Point(15, 55);
            this.numHours.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.numHours.Name = "numHours";
            this.numHours.Size = new System.Drawing.Size(70, 25);
            this.numHours.TabIndex = 1;
            
            // 
            // lblMinutes
            // 
            this.lblMinutes.AutoSize = true;
            this.lblMinutes.Location = new System.Drawing.Point(100, 30);
            this.lblMinutes.Name = "lblMinutes";
            this.lblMinutes.Size = new System.Drawing.Size(55, 19);
            this.lblMinutes.TabIndex = 2;
            this.lblMinutes.Text = "Minutes";
            
            // 
            // numMinutes
            // 
            this.numMinutes.BackColor = System.Drawing.Color.FromArgb(49, 50, 68);
            this.numMinutes.ForeColor = System.Drawing.Color.FromArgb(205, 214, 244);
            this.numMinutes.Location = new System.Drawing.Point(100, 55);
            this.numMinutes.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            this.numMinutes.Name = "numMinutes";
            this.numMinutes.Size = new System.Drawing.Size(70, 25);
            this.numMinutes.TabIndex = 3;
            
            // 
            // lblSeconds
            // 
            this.lblSeconds.AutoSize = true;
            this.lblSeconds.Location = new System.Drawing.Point(185, 30);
            this.lblSeconds.Name = "lblSeconds";
            this.lblSeconds.Size = new System.Drawing.Size(58, 19);
            this.lblSeconds.TabIndex = 4;
            this.lblSeconds.Text = "Seconds";
            
            // 
            // numSeconds
            // 
            this.numSeconds.BackColor = System.Drawing.Color.FromArgb(49, 50, 68);
            this.numSeconds.ForeColor = System.Drawing.Color.FromArgb(205, 214, 244);
            this.numSeconds.Location = new System.Drawing.Point(185, 55);
            this.numSeconds.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            this.numSeconds.Name = "numSeconds";
            this.numSeconds.Size = new System.Drawing.Size(70, 25);
            this.numSeconds.TabIndex = 5;
            
            // 
            // lblMilliseconds
            // 
            this.lblMilliseconds.AutoSize = true;
            this.lblMilliseconds.Location = new System.Drawing.Point(265, 30);
            this.lblMilliseconds.Name = "lblMilliseconds";
            this.lblMilliseconds.Size = new System.Drawing.Size(24, 19);
            this.lblMilliseconds.TabIndex = 6;
            this.lblMilliseconds.Text = "Ms";
            
            // 
            // numMilliseconds
            // 
            this.numMilliseconds.BackColor = System.Drawing.Color.FromArgb(49, 50, 68);
            this.numMilliseconds.ForeColor = System.Drawing.Color.FromArgb(205, 214, 244);
            this.numMilliseconds.Location = new System.Drawing.Point(265, 55);
            this.numMilliseconds.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.numMilliseconds.Name = "numMilliseconds";
            this.numMilliseconds.Size = new System.Drawing.Size(70, 25);
            this.numMilliseconds.TabIndex = 7;
            this.numMilliseconds.Value = new decimal(new int[] { 100, 0, 0, 0 });
            
            // 
            // grpClickType
            // 
            this.grpClickType.Controls.Add(this.rbLeftClick);
            this.grpClickType.Controls.Add(this.rbRightClick);
            this.grpClickType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpClickType.ForeColor = System.Drawing.Color.FromArgb(205, 214, 244);
            this.grpClickType.Location = new System.Drawing.Point(25, 240);
            this.grpClickType.Name = "grpClickType";
            this.grpClickType.Size = new System.Drawing.Size(350, 60);
            this.grpClickType.TabIndex = 4;
            this.grpClickType.TabStop = false;
            this.grpClickType.Text = "Click Type";
            
            // 
            // rbLeftClick
            // 
            this.rbLeftClick.AutoSize = true;
            this.rbLeftClick.Checked = true;
            this.rbLeftClick.Location = new System.Drawing.Point(30, 28);
            this.rbLeftClick.Name = "rbLeftClick";
            this.rbLeftClick.Size = new System.Drawing.Size(119, 23);
            this.rbLeftClick.TabIndex = 0;
            this.rbLeftClick.TabStop = true;
            this.rbLeftClick.Text = "🖱️ Left Click";
            this.rbLeftClick.UseVisualStyleBackColor = true;
            
            // 
            // rbRightClick
            // 
            this.rbRightClick.AutoSize = true;
            this.rbRightClick.Location = new System.Drawing.Point(200, 28);
            this.rbRightClick.Name = "rbRightClick";
            this.rbRightClick.Size = new System.Drawing.Size(128, 23);
            this.rbRightClick.TabIndex = 1;
            this.rbRightClick.Text = "🖱️ Right Click";
            this.rbRightClick.UseVisualStyleBackColor = true;
            
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(25, 320);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(230, 50);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "▶ Start (F6)";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(270, 320);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(105, 50);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "🔄 Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            
            // 
            // lblHotkey
            // 
            this.lblHotkey.AutoSize = true;
            this.lblHotkey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHotkey.ForeColor = System.Drawing.Color.FromArgb(147, 153, 178);
            this.lblHotkey.Location = new System.Drawing.Point(95, 385);
            this.lblHotkey.Name = "lblHotkey";
            this.lblHotkey.Size = new System.Drawing.Size(210, 15);
            this.lblHotkey.TabIndex = 7;
            this.lblHotkey.Text = "Press F6 anytime to Start/Stop clicking";
            
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 46);
            this.ClientSize = new System.Drawing.Size(400, 420);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Auto Clicker";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.grpInterval.ResumeLayout(false);
            this.grpInterval.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeconds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMilliseconds)).EndInit();
            this.grpClickType.ResumeLayout(false);
            this.grpClickType.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblClickCount;
        private System.Windows.Forms.GroupBox grpInterval;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Label lblMinutes;
        private System.Windows.Forms.Label lblSeconds;
        private System.Windows.Forms.Label lblMilliseconds;
        private System.Windows.Forms.NumericUpDown numHours;
        private System.Windows.Forms.NumericUpDown numMinutes;
        private System.Windows.Forms.NumericUpDown numSeconds;
        private System.Windows.Forms.NumericUpDown numMilliseconds;
        private System.Windows.Forms.GroupBox grpClickType;
        private System.Windows.Forms.RadioButton rbLeftClick;
        private System.Windows.Forms.RadioButton rbRightClick;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblHotkey;
    }
}
