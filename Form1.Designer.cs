namespace Space_Shooter
{
    partial class Form1
    {
       
        private System.ComponentModel.IContainer components = null;

     
       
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
            this.gameloop = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // gameloop
            // 
            this.gameloop.Enabled = true;
            this.gameloop.Interval = 30;
            this.gameloop.Tick += new System.EventHandler(this.gameloop_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Space_Shooter.Properties.Resources.DarkSpaceBackground;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(818, 450);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "Space Shooter";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

       
        private System.Windows.Forms.Timer gameloop;
    }
}

