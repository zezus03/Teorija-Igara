namespace pr
{
    partial class IzmeniDodaj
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
            this.textBoxBrojSipki = new System.Windows.Forms.TextBox();
            this.textBoxDuzinaSipki = new System.Windows.Forms.TextBox();
            this.buttonPotvrda = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBoxBrojSipki
            // 
            this.textBoxBrojSipki.Location = new System.Drawing.Point(222, 125);
            this.textBoxBrojSipki.Name = "textBoxBrojSipki";
            this.textBoxBrojSipki.Size = new System.Drawing.Size(100, 20);
            this.textBoxBrojSipki.TabIndex = 0;
            // 
            // textBoxDuzinaSipki
            // 
            this.textBoxDuzinaSipki.Location = new System.Drawing.Point(480, 128);
            this.textBoxDuzinaSipki.Name = "textBoxDuzinaSipki";
            this.textBoxDuzinaSipki.Size = new System.Drawing.Size(100, 20);
            this.textBoxDuzinaSipki.TabIndex = 1;
            // 
            // buttonPotvrda
            // 
            this.buttonPotvrda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.buttonPotvrda.Font = new System.Drawing.Font("Lucida Fax", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.buttonPotvrda.Location = new System.Drawing.Point(325, 211);
            this.buttonPotvrda.Name = "buttonPotvrda";
            this.buttonPotvrda.Size = new System.Drawing.Size(94, 38);
            this.buttonPotvrda.TabIndex = 2;
            this.buttonPotvrda.Text = "Dodaj";
            this.buttonPotvrda.UseVisualStyleBackColor = false;
            this.buttonPotvrda.Click += new System.EventHandler(this.buttonPotvrda_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(107, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Koliko komada:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Rockwell", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(370, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Koliko metara:";
            // 
            // IzmeniDodaj
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(224)))), ((int)(((byte)(181)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonPotvrda);
            this.Controls.Add(this.textBoxDuzinaSipki);
            this.Controls.Add(this.textBoxBrojSipki);
            this.Name = "IzmeniDodaj";
            this.Text = "IzmeniDodaj";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxBrojSipki;
        private System.Windows.Forms.TextBox textBoxDuzinaSipki;
        private System.Windows.Forms.Button buttonPotvrda;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}