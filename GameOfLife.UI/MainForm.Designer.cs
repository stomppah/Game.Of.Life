namespace GameOfLife.UI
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
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            canvas = new System.Windows.Forms.PictureBox();
            startStopBtn = new System.Windows.Forms.Button();
            stepBtn = new System.Windows.Forms.Button();
            clearBtn = new System.Windows.Forms.Button();
            loadBtn = new System.Windows.Forms.Button();
            saveBtn = new System.Windows.Forms.Button();
            openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)canvas).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 1;
            timer1.Tick += timer1_Tick;
            // 
            // canvas
            // 
            canvas.Dock = System.Windows.Forms.DockStyle.Top;
            canvas.Location = new System.Drawing.Point(0, 0);
            canvas.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            canvas.Name = "canvas";
            canvas.Padding = new System.Windows.Forms.Padding(5, 5, 5, 5);
            canvas.Size = new System.Drawing.Size(1262, 829);
            canvas.TabIndex = 0;
            canvas.TabStop = false;
            canvas.Click += canvas_Click;
            canvas.Paint += canvas_Paint;
            canvas.MouseDown += canvas_MouseDown;
            canvas.MouseMove += canvas_MouseMove;
            canvas.MouseUp += canvas_MouseUp;
            // 
            // startStopBtn
            // 
            startStopBtn.Location = new System.Drawing.Point(16, 894);
            startStopBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            startStopBtn.Name = "startStopBtn";
            startStopBtn.Size = new System.Drawing.Size(101, 35);
            startStopBtn.TabIndex = 1;
            startStopBtn.Text = "Start";
            startStopBtn.UseVisualStyleBackColor = true;
            startStopBtn.Click += startStopBtn_Click;
            // 
            // stepBtn
            // 
            stepBtn.Location = new System.Drawing.Point(123, 894);
            stepBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            stepBtn.Name = "stepBtn";
            stepBtn.Size = new System.Drawing.Size(101, 35);
            stepBtn.TabIndex = 2;
            stepBtn.Text = "Step";
            stepBtn.UseVisualStyleBackColor = true;
            stepBtn.Click += stepBtn_Click;
            // 
            // clearBtn
            // 
            clearBtn.Location = new System.Drawing.Point(232, 894);
            clearBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new System.Drawing.Size(101, 35);
            clearBtn.TabIndex = 3;
            clearBtn.Text = "Clear";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += clearBtn_Click;
            // 
            // loadBtn
            // 
            loadBtn.Location = new System.Drawing.Point(1147, 894);
            loadBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            loadBtn.Name = "loadBtn";
            loadBtn.Size = new System.Drawing.Size(101, 35);
            loadBtn.TabIndex = 4;
            loadBtn.Text = "Load";
            loadBtn.UseVisualStyleBackColor = true;
            loadBtn.Click += loadBtn_Click;
            // 
            // saveBtn
            // 
            saveBtn.Location = new System.Drawing.Point(1040, 894);
            saveBtn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new System.Drawing.Size(101, 35);
            saveBtn.TabIndex = 5;
            saveBtn.Text = "Save";
            saveBtn.UseVisualStyleBackColor = true;
            saveBtn.Click += saveBtn_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1262, 939);
            Controls.Add(saveBtn);
            Controls.Add(loadBtn);
            Controls.Add(clearBtn);
            Controls.Add(stepBtn);
            Controls.Add(startStopBtn);
            Controls.Add(canvas);
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "MainForm";
            Load += Window_Load;
            ((System.ComponentModel.ISupportInitialize)canvas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox canvas;
        private System.Windows.Forms.Button startStopBtn;
        private System.Windows.Forms.Button stepBtn;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Button loadBtn;
        private System.Windows.Forms.Button saveBtn;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}