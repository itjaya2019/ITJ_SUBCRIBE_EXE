namespace ITJ_SUBSCRIBE_EXE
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel3 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.sync_expire_status_textbox = new System.Windows.Forms.TextBox();
            this.sync_expire_status_button = new System.Windows.Forms.Button();
            this.sync_expire_status_title = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.send_email_7days_textbox = new System.Windows.Forms.TextBox();
            this.send_email_7days_button = new System.Windows.Forms.Button();
            this.send_email_7days_title = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.send_email_1days_textbox = new System.Windows.Forms.TextBox();
            this.send_email_1days_button = new System.Windows.Forms.Button();
            this.send_email_1days_title = new System.Windows.Forms.Label();
            this.timer_current = new System.Windows.Forms.Timer(this.components);
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.expire_status_sync = new System.ComponentModel.BackgroundWorker();
            this.send_emal_7days_sync = new System.ComponentModel.BackgroundWorker();
            this.send_emal_1days_sync = new System.ComponentModel.BackgroundWorker();
            this.timer_current_text = new System.Windows.Forms.TextBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.sync_payment_status_textbox = new System.Windows.Forms.TextBox();
            this.sync_payment_status_button = new System.Windows.Forms.Button();
            this.sync_payment_status_title = new System.Windows.Forms.Label();
            this.payment_status_sync = new System.ComponentModel.BackgroundWorker();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel3.BackgroundImage")));
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panel3.Location = new System.Drawing.Point(12, 11);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(267, 64);
            this.panel3.TabIndex = 6;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(12, 80);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1002, 467);
            this.tabControl1.TabIndex = 7;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.sync_expire_status_textbox);
            this.tabPage1.Controls.Add(this.sync_expire_status_button);
            this.tabPage1.Controls.Add(this.sync_expire_status_title);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(994, 438);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Sync Expire Status";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // sync_expire_status_textbox
            // 
            this.sync_expire_status_textbox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sync_expire_status_textbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.sync_expire_status_textbox.Location = new System.Drawing.Point(6, 69);
            this.sync_expire_status_textbox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sync_expire_status_textbox.Multiline = true;
            this.sync_expire_status_textbox.Name = "sync_expire_status_textbox";
            this.sync_expire_status_textbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.sync_expire_status_textbox.Size = new System.Drawing.Size(982, 354);
            this.sync_expire_status_textbox.TabIndex = 5;
            // 
            // sync_expire_status_button
            // 
            this.sync_expire_status_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sync_expire_status_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.sync_expire_status_button.Location = new System.Drawing.Point(828, 5);
            this.sync_expire_status_button.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sync_expire_status_button.Name = "sync_expire_status_button";
            this.sync_expire_status_button.Size = new System.Drawing.Size(160, 52);
            this.sync_expire_status_button.TabIndex = 4;
            this.sync_expire_status_button.Text = "SYNC";
            this.sync_expire_status_button.UseVisualStyleBackColor = true;
            this.sync_expire_status_button.Click += new System.EventHandler(this.sync_expire_status_button_Click);
            // 
            // sync_expire_status_title
            // 
            this.sync_expire_status_title.AutoSize = true;
            this.sync_expire_status_title.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.sync_expire_status_title.Location = new System.Drawing.Point(14, 13);
            this.sync_expire_status_title.Name = "sync_expire_status_title";
            this.sync_expire_status_title.Size = new System.Drawing.Size(267, 36);
            this.sync_expire_status_title.TabIndex = 3;
            this.sync_expire_status_title.Text = "Sync Expire Status";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.send_email_7days_textbox);
            this.tabPage2.Controls.Add(this.send_email_7days_button);
            this.tabPage2.Controls.Add(this.send_email_7days_title);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(994, 438);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Send Email 7 days";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // send_email_7days_textbox
            // 
            this.send_email_7days_textbox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.send_email_7days_textbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.send_email_7days_textbox.Location = new System.Drawing.Point(6, 74);
            this.send_email_7days_textbox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.send_email_7days_textbox.Multiline = true;
            this.send_email_7days_textbox.Name = "send_email_7days_textbox";
            this.send_email_7days_textbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.send_email_7days_textbox.Size = new System.Drawing.Size(982, 354);
            this.send_email_7days_textbox.TabIndex = 8;
            // 
            // send_email_7days_button
            // 
            this.send_email_7days_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.send_email_7days_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.send_email_7days_button.Location = new System.Drawing.Point(828, 10);
            this.send_email_7days_button.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.send_email_7days_button.Name = "send_email_7days_button";
            this.send_email_7days_button.Size = new System.Drawing.Size(160, 52);
            this.send_email_7days_button.TabIndex = 7;
            this.send_email_7days_button.Text = "SYNC";
            this.send_email_7days_button.UseVisualStyleBackColor = true;
            this.send_email_7days_button.Click += new System.EventHandler(this.send_email_7days_button_Click);
            // 
            // send_email_7days_title
            // 
            this.send_email_7days_title.AutoSize = true;
            this.send_email_7days_title.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.send_email_7days_title.Location = new System.Drawing.Point(14, 18);
            this.send_email_7days_title.Name = "send_email_7days_title";
            this.send_email_7days_title.Size = new System.Drawing.Size(504, 36);
            this.send_email_7days_title.TabIndex = 6;
            this.send_email_7days_title.Text = "Send Email Request Payment 7 days";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.send_email_1days_textbox);
            this.tabPage3.Controls.Add(this.send_email_1days_button);
            this.tabPage3.Controls.Add(this.send_email_1days_title);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(994, 438);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Send Email 1 day";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // send_email_1days_textbox
            // 
            this.send_email_1days_textbox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.send_email_1days_textbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.send_email_1days_textbox.Location = new System.Drawing.Point(6, 74);
            this.send_email_1days_textbox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.send_email_1days_textbox.Multiline = true;
            this.send_email_1days_textbox.Name = "send_email_1days_textbox";
            this.send_email_1days_textbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.send_email_1days_textbox.Size = new System.Drawing.Size(982, 354);
            this.send_email_1days_textbox.TabIndex = 8;
            // 
            // send_email_1days_button
            // 
            this.send_email_1days_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.send_email_1days_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.send_email_1days_button.Location = new System.Drawing.Point(828, 10);
            this.send_email_1days_button.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.send_email_1days_button.Name = "send_email_1days_button";
            this.send_email_1days_button.Size = new System.Drawing.Size(160, 52);
            this.send_email_1days_button.TabIndex = 7;
            this.send_email_1days_button.Text = "SYNC";
            this.send_email_1days_button.UseVisualStyleBackColor = true;
            this.send_email_1days_button.Click += new System.EventHandler(this.send_email_1days_button_Click);
            // 
            // send_email_1days_title
            // 
            this.send_email_1days_title.AutoSize = true;
            this.send_email_1days_title.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.send_email_1days_title.Location = new System.Drawing.Point(14, 18);
            this.send_email_1days_title.Name = "send_email_1days_title";
            this.send_email_1days_title.Size = new System.Drawing.Size(504, 36);
            this.send_email_1days_title.TabIndex = 6;
            this.send_email_1days_title.Text = "Send Email Request Payment 1 days";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "SUBSCRIBE_INTEGRATION";
            this.notifyIcon1.Visible = true;
            // 
            // expire_status_sync
            // 
            this.expire_status_sync.WorkerReportsProgress = true;
            this.expire_status_sync.WorkerSupportsCancellation = true;
            this.expire_status_sync.DoWork += new System.ComponentModel.DoWorkEventHandler(this.expire_status_sync_DoWork);
            this.expire_status_sync.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.expire_status_sync_ProgressChanged);
            this.expire_status_sync.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.expire_status_sync_RunWorkerCompleted);
            // 
            // send_emal_7days_sync
            // 
            this.send_emal_7days_sync.WorkerReportsProgress = true;
            this.send_emal_7days_sync.WorkerSupportsCancellation = true;
            this.send_emal_7days_sync.DoWork += new System.ComponentModel.DoWorkEventHandler(this.send_email_7days_sync_DoWork);
            this.send_emal_7days_sync.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.send_email_7days_ProgressChanged);
            this.send_emal_7days_sync.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.send_email_7days_RunWorkerCompleted);
            // 
            // send_emal_1days_sync
            // 
            this.send_emal_1days_sync.WorkerReportsProgress = true;
            this.send_emal_1days_sync.WorkerSupportsCancellation = true;
            this.send_emal_1days_sync.DoWork += new System.ComponentModel.DoWorkEventHandler(this.send_email_1days_sync_DoWork);
            this.send_emal_1days_sync.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.send_email_1days_ProgressChanged);
            this.send_emal_1days_sync.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.send_email_1days_RunWorkerCompleted);
            // 
            // timer_current_text
            // 
            this.timer_current_text.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.timer_current_text.BackColor = System.Drawing.SystemColors.Control;
            this.timer_current_text.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.timer_current_text.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timer_current_text.Location = new System.Drawing.Point(818, 11);
            this.timer_current_text.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.timer_current_text.Name = "timer_current_text";
            this.timer_current_text.Size = new System.Drawing.Size(196, 23);
            this.timer_current_text.TabIndex = 8;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.sync_payment_status_textbox);
            this.tabPage4.Controls.Add(this.sync_payment_status_button);
            this.tabPage4.Controls.Add(this.sync_payment_status_title);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(994, 438);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Sync Payment Status";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // sync_payment_status_textbox
            // 
            this.sync_payment_status_textbox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sync_payment_status_textbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.sync_payment_status_textbox.Location = new System.Drawing.Point(6, 74);
            this.sync_payment_status_textbox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sync_payment_status_textbox.Multiline = true;
            this.sync_payment_status_textbox.Name = "sync_payment_status_textbox";
            this.sync_payment_status_textbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.sync_payment_status_textbox.Size = new System.Drawing.Size(982, 354);
            this.sync_payment_status_textbox.TabIndex = 8;
            // 
            // sync_payment_status_button
            // 
            this.sync_payment_status_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sync_payment_status_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.sync_payment_status_button.Location = new System.Drawing.Point(828, 10);
            this.sync_payment_status_button.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sync_payment_status_button.Name = "sync_payment_status_button";
            this.sync_payment_status_button.Size = new System.Drawing.Size(160, 52);
            this.sync_payment_status_button.TabIndex = 7;
            this.sync_payment_status_button.Text = "SYNC";
            this.sync_payment_status_button.UseVisualStyleBackColor = true;
            this.sync_payment_status_button.Click += new System.EventHandler(this.sync_paymeny_status_button_Click);
            // 
            // sync_payment_status_title
            // 
            this.sync_payment_status_title.AutoSize = true;
            this.sync_payment_status_title.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.sync_payment_status_title.Location = new System.Drawing.Point(14, 18);
            this.sync_payment_status_title.Name = "sync_payment_status_title";
            this.sync_payment_status_title.Size = new System.Drawing.Size(297, 36);
            this.sync_payment_status_title.TabIndex = 6;
            this.sync_payment_status_title.Text = "Sync Payment Status";
            // 
            // payment_status_sync
            // 
            this.payment_status_sync.WorkerReportsProgress = true;
            this.payment_status_sync.WorkerSupportsCancellation = true;
            this.payment_status_sync.DoWork += new System.ComponentModel.DoWorkEventHandler(this.payment_status_sync_DoWork);
            this.payment_status_sync.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.payment_status_sync_ProgressChanged);
            this.payment_status_sync.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.payment_status_sync_RunWorkerCompleted);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1026, 548);
            this.Controls.Add(this.timer_current_text);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel3);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormIN_FormClosing);
            this.Load += new System.EventHandler(this.FormIN_Load);
            this.Move += new System.EventHandler(this.FormIN_Move);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox sync_expire_status_textbox;
        private System.Windows.Forms.Button sync_expire_status_button;
        private System.Windows.Forms.Label sync_expire_status_title;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Timer timer_current;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.TextBox send_email_7days_textbox;
        private System.Windows.Forms.Button send_email_7days_button;
        private System.Windows.Forms.Label send_email_7days_title;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TextBox send_email_1days_textbox;
        private System.Windows.Forms.Button send_email_1days_button;
        private System.Windows.Forms.Label send_email_1days_title;
        private System.ComponentModel.BackgroundWorker expire_status_sync;
        private System.ComponentModel.BackgroundWorker send_emal_7days_sync;
        private System.ComponentModel.BackgroundWorker send_emal_1days_sync;
        private System.Windows.Forms.TextBox timer_current_text;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TextBox sync_payment_status_textbox;
        private System.Windows.Forms.Button sync_payment_status_button;
        private System.Windows.Forms.Label sync_payment_status_title;
        private System.ComponentModel.BackgroundWorker payment_status_sync;
    }
}

