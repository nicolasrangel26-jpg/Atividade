namespace Tabuada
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
            label1 = new Label();
            txtnumero = new TextBox();
            btngerar = new Button();
            lsttabuada = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(320, 9);
            label1.Name = "label1";
            label1.Size = new Size(104, 15);
            label1.TabIndex = 0;
            label1.Text = "Digite um numero";
            // 
            // txtnumero
            // 
            txtnumero.Location = new Point(304, 43);
            txtnumero.Name = "txtnumero";
            txtnumero.Size = new Size(120, 23);
            txtnumero.TabIndex = 1;
            // 
            // btngerar
            // 
            btngerar.Location = new Point(333, 337);
            btngerar.Name = "btngerar";
            btngerar.Size = new Size(75, 23);
            btngerar.TabIndex = 2;
            btngerar.Text = "button1";
            btngerar.UseVisualStyleBackColor = true;
            btngerar.Click += btngerar_Click;
            // 
            // lsttabuada
            // 
            lsttabuada.FormattingEnabled = true;
            lsttabuada.ItemHeight = 15;
            lsttabuada.Location = new Point(304, 72);
            lsttabuada.Name = "lsttabuada";
            lsttabuada.Size = new Size(120, 259);
            lsttabuada.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lsttabuada);
            Controls.Add(btngerar);
            Controls.Add(txtnumero);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtnumero;
        private Button btngerar;
        private ListBox lsttabuada;
    }
}
