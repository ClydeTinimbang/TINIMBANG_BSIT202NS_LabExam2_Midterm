namespace OrderingAPP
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
            this.checkBoxPizza = new System.Windows.Forms.CheckBox();
            this.checkBoxBurger = new System.Windows.Forms.CheckBox();
            this.checkBoxFries = new System.Windows.Forms.CheckBox();
            this.checkBoxDrink = new System.Windows.Forms.CheckBox();
            this.priceTxtbox = new System.Windows.Forms.TextBox();
            this.qtyTxtbox = new System.Windows.Forms.TextBox();
            this.discountAmountTxtbox = new System.Windows.Forms.TextBox();
            this.displayListbox = new System.Windows.Forms.ListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnCompute = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.headerLabel = new System.Windows.Forms.Label();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.menuPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.menuPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // checkBoxPizza
            // 
            this.checkBoxPizza.AutoSize = true;
            this.checkBoxPizza.Location = new System.Drawing.Point(24, 24);
            this.checkBoxPizza.Name = "checkBoxPizza";
            this.checkBoxPizza.Size = new System.Drawing.Size(51, 17);
            this.checkBoxPizza.TabIndex = 0;
            this.checkBoxPizza.Text = "Pizza";
            this.checkBoxPizza.UseVisualStyleBackColor = true;
            this.checkBoxPizza.CheckedChanged += new System.EventHandler(this.checkBoxPizza_CheckedChanged);
            // 
            // checkBoxBurger
            // 
            this.checkBoxBurger.AutoSize = true;
            this.checkBoxBurger.Location = new System.Drawing.Point(24, 54);
            this.checkBoxBurger.Name = "checkBoxBurger";
            this.checkBoxBurger.Size = new System.Drawing.Size(57, 17);
            this.checkBoxBurger.TabIndex = 1;
            this.checkBoxBurger.Text = "Burger";
            this.checkBoxBurger.UseVisualStyleBackColor = true;
            this.checkBoxBurger.CheckedChanged += new System.EventHandler(this.checkBoxBurger_CheckedChanged);
            // 
            // checkBoxFries
            // 
            this.checkBoxFries.AutoSize = true;
            this.checkBoxFries.Location = new System.Drawing.Point(24, 84);
            this.checkBoxFries.Name = "checkBoxFries";
            this.checkBoxFries.Size = new System.Drawing.Size(48, 17);
            this.checkBoxFries.TabIndex = 2;
            this.checkBoxFries.Text = "Fries";
            this.checkBoxFries.UseVisualStyleBackColor = true;
            this.checkBoxFries.CheckedChanged += new System.EventHandler(this.checkBoxFries_CheckedChanged);
            // 
            // checkBoxDrink
            // 
            this.checkBoxDrink.AutoSize = true;
            this.checkBoxDrink.Location = new System.Drawing.Point(24, 114);
            this.checkBoxDrink.Name = "checkBoxDrink";
            this.checkBoxDrink.Size = new System.Drawing.Size(51, 17);
            this.checkBoxDrink.TabIndex = 3;
            this.checkBoxDrink.Text = "Drink";
            this.checkBoxDrink.UseVisualStyleBackColor = true;
            this.checkBoxDrink.CheckedChanged += new System.EventHandler(this.checkBoxDrink_CheckedChanged);
            // 
            // priceTxtbox
            // 
            this.priceTxtbox.Location = new System.Drawing.Point(200, 304);
            this.priceTxtbox.Name = "priceTxtbox";
            this.priceTxtbox.ReadOnly = true;
            this.priceTxtbox.Size = new System.Drawing.Size(150, 20);
            this.priceTxtbox.TabIndex = 4;
            // 
            // qtyTxtbox
            // 
            this.qtyTxtbox.Location = new System.Drawing.Point(200, 344);
            this.qtyTxtbox.Name = "qtyTxtbox";
            this.qtyTxtbox.Size = new System.Drawing.Size(150, 20);
            this.qtyTxtbox.TabIndex = 5;
            // 
            // discountAmountTxtbox
            // 
            this.discountAmountTxtbox.Location = new System.Drawing.Point(200, 384);
            this.discountAmountTxtbox.Name = "discountAmountTxtbox";
            this.discountAmountTxtbox.Size = new System.Drawing.Size(150, 20);
            this.discountAmountTxtbox.TabIndex = 6;
            this.discountAmountTxtbox.Text = "0.00";
            // 
            // displayListbox
            // 
            this.displayListbox.FormattingEnabled = true;
            this.displayListbox.Location = new System.Drawing.Point(200, 56);
            this.displayListbox.Name = "displayListbox";
            this.displayListbox.Size = new System.Drawing.Size(360, 212);
            this.displayListbox.TabIndex = 7;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 296);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(92, 32);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add Order";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnCompute
            // 
            this.btnCompute.Location = new System.Drawing.Point(112, 296);
            this.btnCompute.Name = "btnCompute";
            this.btnCompute.Size = new System.Drawing.Size(92, 32);
            this.btnCompute.TabIndex = 9;
            this.btnCompute.Text = "Compute Total";
            this.btnCompute.UseVisualStyleBackColor = true;
            this.btnCompute.Click += new System.EventHandler(this.btnCompute_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(12, 340);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(192, 32);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // headerLabel
            // 
            this.headerLabel.Location = new System.Drawing.Point(0, 0);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(100, 23);
            this.headerLabel.TabIndex = 0;
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.Location = new System.Drawing.Point(0, 0);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(100, 50);
            this.logoPictureBox.TabIndex = 1;
            this.logoPictureBox.TabStop = false;
            // 
            // menuPanel
            // 
            this.menuPanel.Controls.Add(this.checkBoxPizza);
            this.menuPanel.Controls.Add(this.checkBoxBurger);
            this.menuPanel.Controls.Add(this.checkBoxFries);
            this.menuPanel.Controls.Add(this.checkBoxDrink);
            this.menuPanel.Location = new System.Drawing.Point(0, 0);
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.Size = new System.Drawing.Size(200, 100);
            this.menuPanel.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(199)))), ((int)(((byte)(44)))));
            this.ClientSize = new System.Drawing.Size(584, 430);
            this.Controls.Add(this.headerLabel);
            this.Controls.Add(this.logoPictureBox);
            this.Controls.Add(this.menuPanel);
            this.Controls.Add(this.priceTxtbox);
            this.Controls.Add(this.qtyTxtbox);
            this.Controls.Add(this.discountAmountTxtbox);
            this.Controls.Add(this.displayListbox);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnCompute);
            this.Controls.Add(this.btnClear);
            this.Name = "Form1";
            this.Text = "Order ";
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.menuPanel.ResumeLayout(false);
            this.menuPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        // Backing fields
        private System.Windows.Forms.CheckBox checkBoxPizza;
        private System.Windows.Forms.CheckBox checkBoxBurger;
        private System.Windows.Forms.CheckBox checkBoxFries;
        private System.Windows.Forms.CheckBox checkBoxDrink;
        private System.Windows.Forms.TextBox priceTxtbox;
        private System.Windows.Forms.TextBox qtyTxtbox;
        private System.Windows.Forms.TextBox discountAmountTxtbox;
        private System.Windows.Forms.ListBox displayListbox;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnCompute;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Panel menuPanel;
    }
}

