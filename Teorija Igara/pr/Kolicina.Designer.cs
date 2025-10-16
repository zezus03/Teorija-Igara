namespace pr
{
    partial class Kolicina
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonPotvrda = new System.Windows.Forms.Button();
            this.textBoxDuzinaSipki = new System.Windows.Forms.TextBox();
            this.textBoxBrojSipki = new System.Windows.Forms.TextBox();
            this.buttonIseci = new System.Windows.Forms.Button();
            this.listBoxSipke = new System.Windows.Forms.ListBox();
            this.listBoxRezultat = new System.Windows.Forms.ListBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelCrtanje = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Rockwell", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(220, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 15);
            this.label2.TabIndex = 9;
            this.label2.Text = "Koliko metara:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(220, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "Koliko komada:";
            // 
            // buttonPotvrda
            // 
            this.buttonPotvrda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.buttonPotvrda.Font = new System.Drawing.Font("Lucida Fax", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.buttonPotvrda.Location = new System.Drawing.Point(445, 12);
            this.buttonPotvrda.Name = "buttonPotvrda";
            this.buttonPotvrda.Size = new System.Drawing.Size(118, 36);
            this.buttonPotvrda.TabIndex = 7;
            this.buttonPotvrda.Text = "Dodaj";
            this.buttonPotvrda.UseVisualStyleBackColor = false;
            this.buttonPotvrda.Click += new System.EventHandler(this.buttonPotvrda_Click);
            // 
            // textBoxDuzinaSipki
            // 
            this.textBoxDuzinaSipki.Location = new System.Drawing.Point(335, 35);
            this.textBoxDuzinaSipki.Name = "textBoxDuzinaSipki";
            this.textBoxDuzinaSipki.Size = new System.Drawing.Size(100, 20);
            this.textBoxDuzinaSipki.TabIndex = 6;
            // 
            // textBoxBrojSipki
            // 
            this.textBoxBrojSipki.Location = new System.Drawing.Point(335, 9);
            this.textBoxBrojSipki.Name = "textBoxBrojSipki";
            this.textBoxBrojSipki.Size = new System.Drawing.Size(100, 20);
            this.textBoxBrojSipki.TabIndex = 5;
            // 
            // buttonIseci
            // 
            this.buttonIseci.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.buttonIseci.Font = new System.Drawing.Font("Lucida Fax", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.buttonIseci.Location = new System.Drawing.Point(590, 12);
            this.buttonIseci.Name = "buttonIseci";
            this.buttonIseci.Size = new System.Drawing.Size(137, 36);
            this.buttonIseci.TabIndex = 10;
            this.buttonIseci.Text = "Iseci";
            this.buttonIseci.UseVisualStyleBackColor = false;
            this.buttonIseci.Click += new System.EventHandler(this.buttonIseci_Click);
            // 
            // listBoxSipke
            // 
            this.listBoxSipke.FormattingEnabled = true;
            this.listBoxSipke.Location = new System.Drawing.Point(190, 97);
            this.listBoxSipke.Name = "listBoxSipke";
            this.listBoxSipke.Size = new System.Drawing.Size(181, 69);
            this.listBoxSipke.TabIndex = 11;
            // 
            // listBoxRezultat
            // 
            this.listBoxRezultat.FormattingEnabled = true;
            this.listBoxRezultat.Location = new System.Drawing.Point(459, 97);
            this.listBoxRezultat.Name = "listBoxRezultat";
            this.listBoxRezultat.Size = new System.Drawing.Size(245, 69);
            this.listBoxRezultat.TabIndex = 12;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(12, 12);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(191, 69);
            this.listBox1.TabIndex = 13;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // panelCrtanje
            // 
            this.panelCrtanje.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelCrtanje.Location = new System.Drawing.Point(0, 172);
            this.panelCrtanje.Name = "panelCrtanje";
            this.panelCrtanje.Size = new System.Drawing.Size(800, 278);
            this.panelCrtanje.TabIndex = 14;
            this.panelCrtanje.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCrtanje_Paint);
            // 
            // Kolicina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(224)))), ((int)(((byte)(181)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelCrtanje);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.listBoxRezultat);
            this.Controls.Add(this.listBoxSipke);
            this.Controls.Add(this.buttonIseci);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonPotvrda);
            this.Controls.Add(this.textBoxDuzinaSipki);
            this.Controls.Add(this.textBoxBrojSipki);
            this.Name = "Kolicina";
            this.Text = "Kolicina";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonPotvrda;
        private System.Windows.Forms.TextBox textBoxDuzinaSipki;
        private System.Windows.Forms.TextBox textBoxBrojSipki;
        private System.Windows.Forms.Button buttonIseci;
        private System.Windows.Forms.ListBox listBoxSipke;
        private System.Windows.Forms.ListBox listBoxRezultat;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panelCrtanje;
    }
}