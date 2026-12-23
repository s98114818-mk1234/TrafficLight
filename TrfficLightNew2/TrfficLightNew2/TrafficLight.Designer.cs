namespace TrfficLightNew2
{
    partial class TrafficLight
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
            this.btn1Start = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btn2stop = new System.Windows.Forms.Button();
            this.btn3Restart = new System.Windows.Forms.Button();
            this.btn4Red = new System.Windows.Forms.Button();
            this.btn5Yellou = new System.Windows.Forms.Button();
            this.btn6YGreen = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn1Start
            // 
            this.btn1Start.Location = new System.Drawing.Point(523, 133);
            this.btn1Start.Name = "btn1Start";
            this.btn1Start.Size = new System.Drawing.Size(75, 23);
            this.btn1Start.TabIndex = 0;
            this.btn1Start.Text = "Start";
            this.btn1Start.UseVisualStyleBackColor = true;
            this.btn1Start.Click += new System.EventHandler(this.btn1Start_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btn2stop
            // 
            this.btn2stop.Location = new System.Drawing.Point(523, 185);
            this.btn2stop.Name = "btn2stop";
            this.btn2stop.Size = new System.Drawing.Size(75, 23);
            this.btn2stop.TabIndex = 1;
            this.btn2stop.Text = "Stop";
            this.btn2stop.UseVisualStyleBackColor = true;
            this.btn2stop.Click += new System.EventHandler(this.btn2stop_Click);
            // 
            // btn3Restart
            // 
            this.btn3Restart.Location = new System.Drawing.Point(523, 241);
            this.btn3Restart.Name = "btn3Restart";
            this.btn3Restart.Size = new System.Drawing.Size(75, 23);
            this.btn3Restart.TabIndex = 2;
            this.btn3Restart.Text = "Restart";
            this.btn3Restart.UseVisualStyleBackColor = true;
            this.btn3Restart.Click += new System.EventHandler(this.btn3Restart_Click);
            // 
            // btn4Red
            // 
            this.btn4Red.Location = new System.Drawing.Point(190, 118);
            this.btn4Red.Name = "btn4Red";
            this.btn4Red.Size = new System.Drawing.Size(75, 23);
            this.btn4Red.TabIndex = 3;
            this.btn4Red.UseVisualStyleBackColor = true;
            // 
            // btn5Yellou
            // 
            this.btn5Yellou.Location = new System.Drawing.Point(190, 185);
            this.btn5Yellou.Name = "btn5Yellou";
            this.btn5Yellou.Size = new System.Drawing.Size(75, 23);
            this.btn5Yellou.TabIndex = 4;
            this.btn5Yellou.UseVisualStyleBackColor = true;
            // 
            // btn6YGreen
            // 
            this.btn6YGreen.Location = new System.Drawing.Point(190, 241);
            this.btn6YGreen.Name = "btn6YGreen";
            this.btn6YGreen.Size = new System.Drawing.Size(75, 23);
            this.btn6YGreen.TabIndex = 5;
            this.btn6YGreen.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn6YGreen);
            this.Controls.Add(this.btn5Yellou);
            this.Controls.Add(this.btn4Red);
            this.Controls.Add(this.btn3Restart);
            this.Controls.Add(this.btn2stop);
            this.Controls.Add(this.btn1Start);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn1Start;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btn2stop;
        private System.Windows.Forms.Button btn3Restart;
        private System.Windows.Forms.Button btn4Red;
        private System.Windows.Forms.Button btn5Yellou;
        private System.Windows.Forms.Button btn6YGreen;
    }
}

