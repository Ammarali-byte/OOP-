namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            tableLayoutPanel1 = new TableLayoutPanel();
            Clear = new Button();
            button3 = new Button();
            Divide = new Button();
            button1 = new Button();
            button2 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button16 = new Button();
            button17 = new Button();
            button15 = new Button();
            button18 = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(536, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "Calulator";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(button18, 1, 0);
            tableLayoutPanel1.Controls.Add(button15, 1, 4);
            tableLayoutPanel1.Controls.Add(button17, 3, 4);
            tableLayoutPanel1.Controls.Add(button16, 2, 4);
            tableLayoutPanel1.Controls.Add(button14, 0, 4);
            tableLayoutPanel1.Controls.Add(button13, 3, 3);
            tableLayoutPanel1.Controls.Add(button12, 2, 3);
            tableLayoutPanel1.Controls.Add(button11, 1, 3);
            tableLayoutPanel1.Controls.Add(button10, 0, 3);
            tableLayoutPanel1.Controls.Add(button9, 3, 2);
            tableLayoutPanel1.Controls.Add(button8, 2, 2);
            tableLayoutPanel1.Controls.Add(button7, 1, 2);
            tableLayoutPanel1.Controls.Add(button6, 0, 2);
            tableLayoutPanel1.Controls.Add(button5, 3, 1);
            tableLayoutPanel1.Controls.Add(button4, 2, 1);
            tableLayoutPanel1.Controls.Add(button2, 1, 1);
            tableLayoutPanel1.Controls.Add(button1, 0, 1);
            tableLayoutPanel1.Controls.Add(Divide, 3, 0);
            tableLayoutPanel1.Controls.Add(button3, 2, 0);
            tableLayoutPanel1.Controls.Add(Clear, 0, 0);
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.Location = new Point(62, 211);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(376, 371);
            tableLayoutPanel1.TabIndex = 3;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // Clear
            // 
            Clear.BackColor = Color.DarkGray;
            Clear.Dock = DockStyle.Fill;
            Clear.ForeColor = SystemColors.ButtonHighlight;
            Clear.Location = new Point(3, 3);
            Clear.Name = "Clear";
            Clear.Size = new Size(88, 68);
            Clear.TabIndex = 0;
            Clear.Text = "C";
            Clear.UseVisualStyleBackColor = false;
            Clear.Click += button1_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkGray;
            button3.ForeColor = Color.White;
            button3.Location = new Point(191, 3);
            button3.Name = "button3";
            button3.Size = new Size(88, 68);
            button3.TabIndex = 2;
            button3.Text = "%";
            button3.UseVisualStyleBackColor = false;
            button3.Click += this.button3_Click;
            // 
            // Divide
            // 
            Divide.BackColor = Color.DarkGray;
            Divide.Dock = DockStyle.Fill;
            Divide.Location = new Point(285, 3);
            Divide.Name = "Divide";
            Divide.Size = new Size(88, 68);
            Divide.TabIndex = 3;
            Divide.Text = "/";
            Divide.UseVisualStyleBackColor = false;
            Divide.Click += Divide_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkGray;
            button1.ForeColor = Color.White;
            button1.Location = new Point(3, 77);
            button1.Name = "button1";
            button1.Size = new Size(88, 68);
            button1.TabIndex = 20;
            button1.Text = "7";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkGray;
            button2.ForeColor = Color.White;
            button2.Location = new Point(97, 77);
            button2.Name = "button2";
            button2.Size = new Size(88, 68);
            button2.TabIndex = 21;
            button2.Text = "8";
            button2.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkGray;
            button4.ForeColor = Color.White;
            button4.Location = new Point(191, 77);
            button4.Name = "button4";
            button4.Size = new Size(88, 68);
            button4.TabIndex = 22;
            button4.Text = "9";
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.DarkGray;
            button5.ForeColor = Color.White;
            button5.Location = new Point(285, 77);
            button5.Name = "button5";
            button5.Size = new Size(88, 68);
            button5.TabIndex = 23;
            button5.Text = "*";
            button5.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = Color.DarkGray;
            button6.ForeColor = Color.White;
            button6.Location = new Point(3, 151);
            button6.Name = "button6";
            button6.Size = new Size(88, 68);
            button6.TabIndex = 24;
            button6.Text = "4";
            button6.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = Color.DarkGray;
            button7.ForeColor = Color.White;
            button7.Location = new Point(97, 151);
            button7.Name = "button7";
            button7.Size = new Size(88, 68);
            button7.TabIndex = 25;
            button7.Text = "5";
            button7.UseVisualStyleBackColor = false;
            // 
            // button8
            // 
            button8.BackColor = Color.DarkGray;
            button8.ForeColor = Color.White;
            button8.Location = new Point(191, 151);
            button8.Name = "button8";
            button8.Size = new Size(88, 68);
            button8.TabIndex = 26;
            button8.Text = "6";
            button8.UseVisualStyleBackColor = false;
            // 
            // button9
            // 
            button9.BackColor = Color.DarkGray;
            button9.ForeColor = Color.White;
            button9.Location = new Point(285, 151);
            button9.Name = "button9";
            button9.Size = new Size(88, 68);
            button9.TabIndex = 27;
            button9.Text = "-";
            button9.UseVisualStyleBackColor = false;
            // 
            // button10
            // 
            button10.BackColor = Color.DarkGray;
            button10.ForeColor = Color.White;
            button10.Location = new Point(3, 225);
            button10.Name = "button10";
            button10.Size = new Size(88, 68);
            button10.TabIndex = 28;
            button10.Text = "1";
            button10.UseVisualStyleBackColor = false;
            // 
            // button11
            // 
            button11.BackColor = Color.DarkGray;
            button11.ForeColor = Color.White;
            button11.Location = new Point(97, 225);
            button11.Name = "button11";
            button11.Size = new Size(88, 68);
            button11.TabIndex = 29;
            button11.Text = "2";
            button11.UseVisualStyleBackColor = false;
            // 
            // button12
            // 
            button12.BackColor = Color.DarkGray;
            button12.ForeColor = Color.White;
            button12.Location = new Point(191, 225);
            button12.Name = "button12";
            button12.Size = new Size(88, 68);
            button12.TabIndex = 30;
            button12.Text = "3";
            button12.UseVisualStyleBackColor = false;
            // 
            // button13
            // 
            button13.BackColor = Color.DarkGray;
            button13.ForeColor = Color.White;
            button13.Location = new Point(285, 225);
            button13.Name = "button13";
            button13.Size = new Size(88, 68);
            button13.TabIndex = 31;
            button13.Text = "+";
            button13.UseVisualStyleBackColor = false;
            // 
            // button14
            // 
            button14.BackColor = Color.DarkGray;
            button14.ForeColor = Color.White;
            button14.Location = new Point(3, 299);
            button14.Name = "button14";
            button14.Size = new Size(88, 68);
            button14.TabIndex = 32;
            button14.Text = ".";
            button14.UseVisualStyleBackColor = false;
            // 
            // button16
            // 
            button16.BackColor = Color.DarkGray;
            button16.ForeColor = Color.White;
            button16.Location = new Point(191, 299);
            button16.Name = "button16";
            button16.Size = new Size(88, 68);
            button16.TabIndex = 34;
            button16.Text = "00";
            button16.UseVisualStyleBackColor = false;
            // 
            // button17
            // 
            button17.BackColor = Color.DarkGray;
            button17.ForeColor = Color.White;
            button17.Location = new Point(285, 299);
            button17.Name = "button17";
            button17.Size = new Size(88, 68);
            button17.TabIndex = 35;
            button17.Text = "=";
            button17.UseVisualStyleBackColor = false;
            // 
            // button15
            // 
            button15.BackColor = Color.DarkGray;
            button15.ForeColor = Color.White;
            button15.Location = new Point(97, 299);
            button15.Name = "button15";
            button15.Size = new Size(88, 68);
            button15.TabIndex = 36;
            button15.Text = "0";
            button15.UseVisualStyleBackColor = false;
            // 
            // button18
            // 
            button18.BackColor = Color.DarkGray;
            button18.ForeColor = Color.White;
            button18.Location = new Point(97, 3);
            button18.Name = "button18";
            button18.Size = new Size(88, 68);
            button18.TabIndex = 37;
            button18.Text = "⌫";
            button18.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AccessibleName = "Click Me ";
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            ClientSize = new Size(536, 594);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(menuStrip1);
            ForeColor = Color.White;
            MainMenuStrip = menuStrip1;
            MinimizeBox = false;
            Name = "Form1";
            Text = "⌫";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private MenuStrip menuStrip1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button Divide;
        private Button button3;
        private Button Clear;
        private Button button2;
        private Button button1;
        private Button button17;
        private Button button16;
        private Button button14;
        private Button button13;
        private Button button12;
        private Button button11;
        private Button button10;
        private Button button9;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button15;
        private Button button18;
    }
}
