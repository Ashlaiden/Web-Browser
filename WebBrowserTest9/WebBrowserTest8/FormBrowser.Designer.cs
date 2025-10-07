namespace WebBrowserTest8
{
    partial class FormBrowser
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
            this.panelbrowser = new System.Windows.Forms.Panel();
            this.pnlwebbrowser = new System.Windows.Forms.Panel();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.pbfavorite = new System.Windows.Forms.PictureBox();
            this.txturl = new System.Windows.Forms.TextBox();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.pbmenu = new System.Windows.Forms.PictureBox();
            this.pbsearch = new System.Windows.Forms.PictureBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pbhome = new System.Windows.Forms.PictureBox();
            this.pbrefresh = new System.Windows.Forms.PictureBox();
            this.pbgoforward = new System.Windows.Forms.PictureBox();
            this.pbgoback = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelbrowser.SuspendLayout();
            this.pnlwebbrowser.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbfavorite)).BeginInit();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbmenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbsearch)).BeginInit();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbhome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbrefresh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbgoforward)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbgoback)).BeginInit();
            this.SuspendLayout();
            // 
            // panelbrowser
            // 
            this.panelbrowser.Controls.Add(this.pnlwebbrowser);
            this.panelbrowser.Controls.Add(this.panel3);
            this.panelbrowser.Controls.Add(this.panel2);
            this.panelbrowser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelbrowser.Location = new System.Drawing.Point(0, 0);
            this.panelbrowser.Name = "panelbrowser";
            this.panelbrowser.Size = new System.Drawing.Size(1700, 900);
            this.panelbrowser.TabIndex = 0;
            // 
            // pnlwebbrowser
            // 
            this.pnlwebbrowser.Controls.Add(this.webBrowser1);
            this.pnlwebbrowser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlwebbrowser.Location = new System.Drawing.Point(0, 55);
            this.pnlwebbrowser.Name = "pnlwebbrowser";
            this.pnlwebbrowser.Size = new System.Drawing.Size(1700, 845);
            this.pnlwebbrowser.TabIndex = 2;
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(0, 0);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(1700, 845);
            this.webBrowser1.TabIndex = 0;
            this.webBrowser1.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(this.webBrowser1_DocumentCompleted);
            this.webBrowser1.Navigated += new System.Windows.Forms.WebBrowserNavigatedEventHandler(this.webBrowser1_Navigated);
            this.webBrowser1.Navigating += new System.Windows.Forms.WebBrowserNavigatingEventHandler(this.webBrowser1_Navigating);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel8);
            this.panel3.Controls.Add(this.panel7);
            this.panel3.Controls.Add(this.panel6);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 10);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1700, 45);
            this.panel3.TabIndex = 1;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.pbfavorite);
            this.panel8.Controls.Add(this.txturl);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel8.Location = new System.Drawing.Point(180, 2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1385, 41);
            this.panel8.TabIndex = 2;
            // 
            // pbfavorite
            // 
            this.pbfavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbfavorite.Dock = System.Windows.Forms.DockStyle.Right;
            this.pbfavorite.Location = new System.Drawing.Point(1355, 0);
            this.pbfavorite.Name = "pbfavorite";
            this.pbfavorite.Size = new System.Drawing.Size(30, 41);
            this.pbfavorite.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbfavorite.TabIndex = 5;
            this.pbfavorite.TabStop = false;
            this.pbfavorite.Click += new System.EventHandler(this.pbfavorite_Click);
            // 
            // txturl
            // 
            this.txturl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txturl.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txturl.Location = new System.Drawing.Point(0, 0);
            this.txturl.Name = "txturl";
            this.txturl.Size = new System.Drawing.Size(1385, 41);
            this.txturl.TabIndex = 0;
            this.txturl.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txturl_MouseClick);
            this.txturl.Leave += new System.EventHandler(this.txturl_Leave);
            // 
            // panel7
            // 
            this.panel7.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel7.Location = new System.Drawing.Point(180, 43);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1385, 2);
            this.panel7.TabIndex = 2;
            // 
            // panel6
            // 
            this.panel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel6.Location = new System.Drawing.Point(180, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1385, 2);
            this.panel6.TabIndex = 2;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.pbmenu);
            this.panel5.Controls.Add(this.pbsearch);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel5.Location = new System.Drawing.Point(1565, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(135, 45);
            this.panel5.TabIndex = 2;
            // 
            // pbmenu
            // 
            this.pbmenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbmenu.Dock = System.Windows.Forms.DockStyle.Right;
            this.pbmenu.Location = new System.Drawing.Point(90, 0);
            this.pbmenu.Name = "pbmenu";
            this.pbmenu.Size = new System.Drawing.Size(45, 45);
            this.pbmenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbmenu.TabIndex = 4;
            this.pbmenu.TabStop = false;
            this.pbmenu.Click += new System.EventHandler(this.pbmenu_Click);
            // 
            // pbsearch
            // 
            this.pbsearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbsearch.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbsearch.Location = new System.Drawing.Point(0, 0);
            this.pbsearch.Name = "pbsearch";
            this.pbsearch.Size = new System.Drawing.Size(45, 45);
            this.pbsearch.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbsearch.TabIndex = 3;
            this.pbsearch.TabStop = false;
            this.pbsearch.Click += new System.EventHandler(this.pbsearch_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.pbhome);
            this.panel4.Controls.Add(this.pbrefresh);
            this.panel4.Controls.Add(this.pbgoforward);
            this.panel4.Controls.Add(this.pbgoback);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(180, 45);
            this.panel4.TabIndex = 2;
            // 
            // pbhome
            // 
            this.pbhome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbhome.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbhome.Location = new System.Drawing.Point(135, 0);
            this.pbhome.Name = "pbhome";
            this.pbhome.Size = new System.Drawing.Size(45, 45);
            this.pbhome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbhome.TabIndex = 5;
            this.pbhome.TabStop = false;
            this.pbhome.Click += new System.EventHandler(this.pbhome_Click);
            // 
            // pbrefresh
            // 
            this.pbrefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbrefresh.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbrefresh.Location = new System.Drawing.Point(90, 0);
            this.pbrefresh.Name = "pbrefresh";
            this.pbrefresh.Size = new System.Drawing.Size(45, 45);
            this.pbrefresh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbrefresh.TabIndex = 4;
            this.pbrefresh.TabStop = false;
            this.pbrefresh.Click += new System.EventHandler(this.pbrefresh_Click);
            // 
            // pbgoforward
            // 
            this.pbgoforward.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbgoforward.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbgoforward.Location = new System.Drawing.Point(45, 0);
            this.pbgoforward.Name = "pbgoforward";
            this.pbgoforward.Size = new System.Drawing.Size(45, 45);
            this.pbgoforward.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbgoforward.TabIndex = 3;
            this.pbgoforward.TabStop = false;
            this.pbgoforward.Click += new System.EventHandler(this.pbgoforward_Click);
            // 
            // pbgoback
            // 
            this.pbgoback.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbgoback.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbgoback.Location = new System.Drawing.Point(0, 0);
            this.pbgoback.Name = "pbgoback";
            this.pbgoback.Size = new System.Drawing.Size(45, 45);
            this.pbgoback.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbgoback.TabIndex = 2;
            this.pbgoback.TabStop = false;
            this.pbgoback.Click += new System.EventHandler(this.pbgoback_Click);
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1700, 10);
            this.panel2.TabIndex = 0;
            // 
            // FormBrowser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1700, 900);
            this.Controls.Add(this.panelbrowser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormBrowser";
            this.Text = "FormBrowser";
            this.Load += new System.EventHandler(this.FormBrowser_Load);
            this.panelbrowser.ResumeLayout(false);
            this.pnlwebbrowser.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbfavorite)).EndInit();
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbmenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbsearch)).EndInit();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbhome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbrefresh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbgoforward)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbgoback)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelbrowser;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.TextBox txturl;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox pbhome;
        private System.Windows.Forms.PictureBox pbrefresh;
        private System.Windows.Forms.PictureBox pbgoforward;
        private System.Windows.Forms.PictureBox pbgoback;
        private System.Windows.Forms.PictureBox pbfavorite;
        private System.Windows.Forms.PictureBox pbmenu;
        private System.Windows.Forms.PictureBox pbsearch;
        private System.Windows.Forms.Panel pnlwebbrowser;
        private System.Windows.Forms.WebBrowser webBrowser1;
    }
}