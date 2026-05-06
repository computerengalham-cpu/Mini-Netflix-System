namespace project1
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.TextMovieTitle = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textgenre = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.NumRating = new System.Windows.Forms.NumericUpDown();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblwatchcount = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textusername = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnwatch = new System.Windows.Forms.Button();
            this.btnrate = new System.Windows.Forms.Button();
            this.lstlog = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumRating)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label1.Font = new System.Drawing.Font("MV Boli", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(313, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mini Netflix System ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.NumRating);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textgenre);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.TextMovieTitle);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Location = new System.Drawing.Point(135, 151);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(288, 145);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Movie Information";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Title:";
            // 
            // TextMovieTitle
            // 
            this.TextMovieTitle.Location = new System.Drawing.Point(65, 38);
            this.TextMovieTitle.Name = "TextMovieTitle";
            this.TextMovieTitle.Size = new System.Drawing.Size(100, 22);
            this.TextMovieTitle.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Genre:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // textgenre
            // 
            this.textgenre.Location = new System.Drawing.Point(75, 74);
            this.textgenre.Name = "textgenre";
            this.textgenre.Size = new System.Drawing.Size(100, 22);
            this.textgenre.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "initial rating(1-10):";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // NumRating
            // 
            this.NumRating.Location = new System.Drawing.Point(138, 114);
            this.NumRating.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.NumRating.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumRating.Name = "NumRating";
            this.NumRating.Size = new System.Drawing.Size(120, 22);
            this.NumRating.TabIndex = 5;
            this.NumRating.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.lblwatchcount);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.textusername);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox2.Location = new System.Drawing.Point(470, 151);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(288, 145);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "user profile:";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 114);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 4;
            // 
            // lblwatchcount
            // 
            this.lblwatchcount.Location = new System.Drawing.Point(116, 74);
            this.lblwatchcount.Name = "lblwatchcount";
            this.lblwatchcount.Size = new System.Drawing.Size(100, 22);
            this.lblwatchcount.TabIndex = 3;
            this.lblwatchcount.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(22, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 16);
            this.label6.TabIndex = 2;
            this.label6.Text = "watch count:";
            // 
            // textusername
            // 
            this.textusername.Location = new System.Drawing.Point(98, 38);
            this.textusername.Name = "textusername";
            this.textusername.Size = new System.Drawing.Size(100, 22);
            this.textusername.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(22, 38);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 16);
            this.label7.TabIndex = 0;
            this.label7.Text = "username:";
            // 
            // btnwatch
            // 
            this.btnwatch.Location = new System.Drawing.Point(254, 387);
            this.btnwatch.Name = "btnwatch";
            this.btnwatch.Size = new System.Drawing.Size(84, 24);
            this.btnwatch.TabIndex = 7;
            this.btnwatch.Text = "watch movie";
            this.btnwatch.UseVisualStyleBackColor = true;
            this.btnwatch.Click += new System.EventHandler(this.btnwatch_Click);
            // 
            // btnrate
            // 
            this.btnrate.Location = new System.Drawing.Point(408, 388);
            this.btnrate.Name = "btnrate";
            this.btnrate.Size = new System.Drawing.Size(84, 23);
            this.btnrate.TabIndex = 8;
            this.btnrate.Text = "rate movie";
            this.btnrate.UseVisualStyleBackColor = true;
            this.btnrate.Click += new System.EventHandler(this.btnrate_Click);
            // 
            // lstlog
            // 
            this.lstlog.FormattingEnabled = true;
            this.lstlog.Location = new System.Drawing.Point(273, 477);
            this.lstlog.Name = "lstlog";
            this.lstlog.Size = new System.Drawing.Size(205, 95);
            this.lstlog.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(974, 645);
            this.Controls.Add(this.lstlog);
            this.Controls.Add(this.btnrate);
            this.Controls.Add(this.btnwatch);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumRating)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox TextMovieTitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textgenre;
        private System.Windows.Forms.NumericUpDown NumRating;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox lblwatchcount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textusername;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnwatch;
        private System.Windows.Forms.Button btnrate;
        private System.Windows.Forms.ListBox lstlog;
    }
}

