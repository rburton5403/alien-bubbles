namespace BubblesGame
{
    partial class BubblesWindow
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
            this.pnlGame = new BubblesGame.DoubleBufferPanel();
            this.pnlIntro = new System.Windows.Forms.Panel();
            this.btnQuitGame = new System.Windows.Forms.Button();
            this.btnPlayGame = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.timerPlay = new System.Windows.Forms.Timer(this.components);
            this.pnlIntro.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGame
            // 
            this.pnlGame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGame.Location = new System.Drawing.Point(0, 0);
            this.pnlGame.Name = "pnlGame";
            this.pnlGame.Size = new System.Drawing.Size(782, 557);
            this.pnlGame.TabIndex = 1;
            this.pnlGame.Visible = false;
            this.pnlGame.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGame_Paint);
            // 
            // pnlIntro
            // 
            this.pnlIntro.Controls.Add(this.btnQuitGame);
            this.pnlIntro.Controls.Add(this.btnPlayGame);
            this.pnlIntro.Controls.Add(this.label1);
            this.pnlIntro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIntro.Location = new System.Drawing.Point(0, 0);
            this.pnlIntro.Name = "pnlIntro";
            this.pnlIntro.Size = new System.Drawing.Size(782, 557);
            this.pnlIntro.TabIndex = 2;
            // 
            // btnQuitGame
            // 
            this.btnQuitGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitGame.Location = new System.Drawing.Point(295, 320);
            this.btnQuitGame.Name = "btnQuitGame";
            this.btnQuitGame.Size = new System.Drawing.Size(212, 51);
            this.btnQuitGame.TabIndex = 2;
            this.btnQuitGame.Text = "Quit Game";
            this.btnQuitGame.UseVisualStyleBackColor = true;
            this.btnQuitGame.Click += new System.EventHandler(this.btnQuitGame_Click);
            // 
            // btnPlayGame
            // 
            this.btnPlayGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlayGame.Location = new System.Drawing.Point(295, 236);
            this.btnPlayGame.Name = "btnPlayGame";
            this.btnPlayGame.Size = new System.Drawing.Size(212, 53);
            this.btnPlayGame.TabIndex = 1;
            this.btnPlayGame.Text = "Play Game";
            this.btnPlayGame.UseVisualStyleBackColor = true;
            this.btnPlayGame.Click += new System.EventHandler(this.btnPlayGame_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 34F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Coral;
            this.label1.Location = new System.Drawing.Point(284, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 65);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bubbles";
            // 
            // timerPlay
            // 
            this.timerPlay.Interval = 16;
            this.timerPlay.Tick += new System.EventHandler(this.timerPlay_Tick);
            // 
            // BubblesWindow
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(782, 557);
            this.Controls.Add(this.pnlIntro);
            this.Controls.Add(this.pnlGame);
            this.Name = "BubblesWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bubbles";
            this.Load += new System.EventHandler(this.BubblesWindow_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.BubblesWindow_KeyPress);
            this.pnlIntro.ResumeLayout(false);
            this.pnlIntro.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DoubleBufferPanel pnlGame;
        private System.Windows.Forms.Panel pnlIntro;
        private System.Windows.Forms.Button btnQuitGame;
        private System.Windows.Forms.Button btnPlayGame;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timerPlay;
    }
}