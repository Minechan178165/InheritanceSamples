namespace InheritanceSamples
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
            buttonAnimal = new Button();
            buttonCat = new Button();
            textBoxAnimalColor = new TextBox();
            textBoxAnimalSmell = new TextBox();
            textBoxAnimalFlavor = new TextBox();
            textBoxSing = new TextBox();
            textBoxCatColor = new TextBox();
            textBoxCatSmell = new TextBox();
            textBoxCatFlavor = new TextBox();
            textBoxCatEar = new TextBox();
            textBoxCatSing = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // buttonAnimal
            // 
            buttonAnimal.Location = new Point(115, 34);
            buttonAnimal.Name = "buttonAnimal";
            buttonAnimal.Size = new Size(150, 34);
            buttonAnimal.TabIndex = 0;
            buttonAnimal.Text = "動物クッキー";
            buttonAnimal.UseVisualStyleBackColor = true;
            buttonAnimal.Click += buttonAnimal_Click;
            // 
            // buttonCat
            // 
            buttonCat.Location = new Point(333, 34);
            buttonCat.Name = "buttonCat";
            buttonCat.Size = new Size(142, 34);
            buttonCat.TabIndex = 1;
            buttonCat.Text = "猫クッキー";
            buttonCat.UseVisualStyleBackColor = true;
            buttonCat.Click += buttonCat_Click;
            // 
            // textBoxAnimalColor
            // 
            textBoxAnimalColor.Location = new Point(115, 94);
            textBoxAnimalColor.Name = "textBoxAnimalColor";
            textBoxAnimalColor.Size = new Size(150, 31);
            textBoxAnimalColor.TabIndex = 2;
            // 
            // textBoxAnimalSmell
            // 
            textBoxAnimalSmell.Location = new Point(115, 154);
            textBoxAnimalSmell.Name = "textBoxAnimalSmell";
            textBoxAnimalSmell.Size = new Size(150, 31);
            textBoxAnimalSmell.TabIndex = 3;
            // 
            // textBoxAnimalFlavor
            // 
            textBoxAnimalFlavor.Location = new Point(115, 214);
            textBoxAnimalFlavor.Name = "textBoxAnimalFlavor";
            textBoxAnimalFlavor.Size = new Size(150, 31);
            textBoxAnimalFlavor.TabIndex = 4;
            // 
            // textBoxSing
            // 
            textBoxSing.Location = new Point(115, 332);
            textBoxSing.Name = "textBoxSing";
            textBoxSing.Size = new Size(150, 31);
            textBoxSing.TabIndex = 5;
            // 
            // textBoxCatColor
            // 
            textBoxCatColor.Location = new Point(333, 94);
            textBoxCatColor.Name = "textBoxCatColor";
            textBoxCatColor.Size = new Size(150, 31);
            textBoxCatColor.TabIndex = 6;
            // 
            // textBoxCatSmell
            // 
            textBoxCatSmell.Location = new Point(333, 154);
            textBoxCatSmell.Name = "textBoxCatSmell";
            textBoxCatSmell.Size = new Size(150, 31);
            textBoxCatSmell.TabIndex = 7;
            // 
            // textBoxCatFlavor
            // 
            textBoxCatFlavor.Location = new Point(333, 214);
            textBoxCatFlavor.Name = "textBoxCatFlavor";
            textBoxCatFlavor.Size = new Size(150, 31);
            textBoxCatFlavor.TabIndex = 8;
            // 
            // textBoxCatEar
            // 
            textBoxCatEar.Location = new Point(333, 275);
            textBoxCatEar.Name = "textBoxCatEar";
            textBoxCatEar.Size = new Size(150, 31);
            textBoxCatEar.TabIndex = 9;
            // 
            // textBoxCatSing
            // 
            textBoxCatSing.Location = new Point(333, 332);
            textBoxCatSing.Name = "textBoxCatSing";
            textBoxCatSing.Size = new Size(150, 31);
            textBoxCatSing.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 94);
            label1.Name = "label1";
            label1.Size = new Size(30, 25);
            label1.TabIndex = 11;
            label1.Text = "色";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 160);
            label2.Name = "label2";
            label2.Size = new Size(45, 25);
            label2.TabIndex = 12;
            label2.Text = "匂い";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 220);
            label3.Name = "label3";
            label3.Size = new Size(30, 25);
            label3.TabIndex = 13;
            label3.Text = "味";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 275);
            label4.Name = "label4";
            label4.Size = new Size(63, 25);
            label4.TabIndex = 14;
            label4.Text = "耳の形";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 338);
            label5.Name = "label5";
            label5.Size = new Size(62, 25);
            label5.TabIndex = 15;
            label5.Text = "鳴き声";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(529, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxCatSing);
            Controls.Add(textBoxCatEar);
            Controls.Add(textBoxCatFlavor);
            Controls.Add(textBoxCatSmell);
            Controls.Add(textBoxCatColor);
            Controls.Add(textBoxSing);
            Controls.Add(textBoxAnimalFlavor);
            Controls.Add(textBoxAnimalSmell);
            Controls.Add(textBoxAnimalColor);
            Controls.Add(buttonCat);
            Controls.Add(buttonAnimal);
            Name = "Form1";
            Text = "継承のサンプル";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonAnimal;
        private Button buttonCat;
        private TextBox textBoxAnimalColor;
        private TextBox textBoxAnimalSmell;
        private TextBox textBoxAnimalFlavor;
        private TextBox textBoxSing;
        private TextBox textBoxCatColor;
        private TextBox textBoxCatSmell;
        private TextBox textBoxCatFlavor;
        private TextBox textBoxCatEar;
        private TextBox textBoxCatSing;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
