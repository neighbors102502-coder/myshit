namespace WindowsFormsApp2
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
            this.txtpayment = new System.Windows.Forms.TextBox();
            this.txtchange = new System.Windows.Forms.TextBox();
            this.btncomputeall = new System.Windows.Forms.Button();
            this.rdo200 = new System.Windows.Forms.RadioButton();
            this.rdo250 = new System.Windows.Forms.RadioButton();
            this.rdo300 = new System.Windows.Forms.RadioButton();
            this.chk100 = new System.Windows.Forms.CheckBox();
            this.chk50 = new System.Windows.Forms.CheckBox();
            this.chk20 = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.txtorder = new System.Windows.Forms.TextBox();
            this.txttotalamount = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtchanger = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtpayment
            // 
            this.txtpayment.Location = new System.Drawing.Point(30, 29);
            this.txtpayment.Name = "txtpayment";
            this.txtpayment.Size = new System.Drawing.Size(150, 20);
            this.txtpayment.TabIndex = 0;
            this.txtpayment.Text = "0";
            // 
            // txtchange
            // 
            this.txtchange.Location = new System.Drawing.Point(30, 68);
            this.txtchange.Name = "txtchange";
            this.txtchange.Size = new System.Drawing.Size(191, 20);
            this.txtchange.TabIndex = 1;
            // 
            // btncomputeall
            // 
            this.btncomputeall.Location = new System.Drawing.Point(127, 187);
            this.btncomputeall.Name = "btncomputeall";
            this.btncomputeall.Size = new System.Drawing.Size(94, 23);
            this.btncomputeall.TabIndex = 2;
            this.btncomputeall.Text = "proceed";
            this.btncomputeall.UseVisualStyleBackColor = true;
            this.btncomputeall.Click += new System.EventHandler(this.btncomputeall_Click);
            // 
            // rdo200
            // 
            this.rdo200.AutoSize = true;
            this.rdo200.Location = new System.Drawing.Point(60, 106);
            this.rdo200.Name = "rdo200";
            this.rdo200.Size = new System.Drawing.Size(69, 17);
            this.rdo200.TabIndex = 3;
            this.rdo200.TabStop = true;
            this.rdo200.Text = "small 200";
            this.rdo200.UseVisualStyleBackColor = true;
            // 
            // rdo250
            // 
            this.rdo250.AutoSize = true;
            this.rdo250.Location = new System.Drawing.Point(60, 129);
            this.rdo250.Name = "rdo250";
            this.rdo250.Size = new System.Drawing.Size(82, 17);
            this.rdo250.TabIndex = 4;
            this.rdo250.TabStop = true;
            this.rdo250.Text = "medium 250";
            this.rdo250.UseVisualStyleBackColor = true;
            // 
            // rdo300
            // 
            this.rdo300.AutoSize = true;
            this.rdo300.Location = new System.Drawing.Point(60, 152);
            this.rdo300.Name = "rdo300";
            this.rdo300.Size = new System.Drawing.Size(69, 17);
            this.rdo300.TabIndex = 5;
            this.rdo300.TabStop = true;
            this.rdo300.Text = "large 300";
            this.rdo300.UseVisualStyleBackColor = true;
            // 
            // chk100
            // 
            this.chk100.AutoSize = true;
            this.chk100.Location = new System.Drawing.Point(209, 107);
            this.chk100.Name = "chk100";
            this.chk100.Size = new System.Drawing.Size(88, 17);
            this.chk100.TabIndex = 6;
            this.chk100.Text = "peparoni 100";
            this.chk100.UseVisualStyleBackColor = true;
            // 
            // chk50
            // 
            this.chk50.AutoSize = true;
            this.chk50.Location = new System.Drawing.Point(209, 130);
            this.chk50.Name = "chk50";
            this.chk50.Size = new System.Drawing.Size(81, 17);
            this.chk50.TabIndex = 7;
            this.chk50.Text = "hawaian 50";
            this.chk50.UseVisualStyleBackColor = true;
            // 
            // chk20
            // 
            this.chk20.AutoSize = true;
            this.chk20.Location = new System.Drawing.Point(209, 154);
            this.chk20.Name = "chk20";
            this.chk20.Size = new System.Drawing.Size(71, 17);
            this.chk20.TabIndex = 8;
            this.chk20.Text = "bacon 20";
            this.chk20.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtchanger);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txttotalamount);
            this.panel1.Controls.Add(this.txtorder);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtchange);
            this.panel1.Controls.Add(this.chk20);
            this.panel1.Controls.Add(this.txtpayment);
            this.panel1.Controls.Add(this.chk50);
            this.panel1.Controls.Add(this.btncomputeall);
            this.panel1.Controls.Add(this.chk100);
            this.panel1.Controls.Add(this.rdo200);
            this.panel1.Controls.Add(this.rdo300);
            this.panel1.Controls.Add(this.rdo250);
            this.panel1.Enabled = false;
            this.panel1.Location = new System.Drawing.Point(35, 27);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(353, 237);
            this.panel1.TabIndex = 9;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(45, 270);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(330, 23);
            this.button2.TabIndex = 10;
            this.button2.Text = "start transaction";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(45, 299);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(330, 23);
            this.button3.TabIndex = 11;
            this.button3.Text = "end transaction";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(235, 212);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "how many order?";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "payment";
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(227, 65);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(102, 23);
            this.button4.TabIndex = 14;
            this.button4.Text = "compute";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // txtorder
            // 
            this.txtorder.Location = new System.Drawing.Point(226, 189);
            this.txtorder.Name = "txtorder";
            this.txtorder.Size = new System.Drawing.Size(103, 20);
            this.txtorder.TabIndex = 15;
            this.txtorder.Text = "0";
            // 
            // txttotalamount
            // 
            this.txttotalamount.Location = new System.Drawing.Point(186, 29);
            this.txttotalamount.Name = "txttotalamount";
            this.txttotalamount.Size = new System.Drawing.Size(143, 20);
            this.txttotalamount.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(193, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 13);
            this.label3.TabIndex = 17;
            this.label3.Text = "total amount";
            // 
            // txtchanger
            // 
            this.txtchanger.Location = new System.Drawing.Point(30, 187);
            this.txtchanger.Name = "txtchanger";
            this.txtchanger.Size = new System.Drawing.Size(91, 20);
            this.txtchanger.TabIndex = 16;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(39, 212);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "your change";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(438, 450);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtpayment;
        private System.Windows.Forms.TextBox txtchange;
        private System.Windows.Forms.Button btncomputeall;
        private System.Windows.Forms.RadioButton rdo200;
        private System.Windows.Forms.RadioButton rdo250;
        private System.Windows.Forms.RadioButton rdo300;
        private System.Windows.Forms.CheckBox chk100;
        private System.Windows.Forms.CheckBox chk50;
        private System.Windows.Forms.CheckBox chk20;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txttotalamount;
        private System.Windows.Forms.TextBox txtorder;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtchanger;
    }
}

