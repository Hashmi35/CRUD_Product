namespace CRUD_product
{
    partial class Adding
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
            id = new TextBox();
            name = new TextBox();
            category = new ComboBox();
            price = new TextBox();
            stock = new TextBox();
            save = new Button();
            SuspendLayout();
            // 
            // id
            // 
            id.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            id.Location = new Point(263, 76);
            id.Name = "id";
            id.PlaceholderText = "id";
            id.Size = new Size(742, 57);
            id.TabIndex = 0;
            // 
            // name
            // 
            name.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            name.Location = new Point(263, 178);
            name.Name = "name";
            name.PlaceholderText = "Prodcut name";
            name.Size = new Size(742, 57);
            name.TabIndex = 1;
            // 
            // category
            // 
            category.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            category.FormattingEnabled = true;
            category.Items.AddRange(new object[] { "Snacks & Chips", "Biscuits & Bakery", "Soft Drinks", "Juice & Dairy", "Coffee & Tea", "Water" });
            category.Location = new Point(263, 288);
            category.Name = "category";
            category.Size = new Size(742, 58);
            category.TabIndex = 2;
            // 
            // price
            // 
            price.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            price.Location = new Point(263, 418);
            price.Name = "price";
            price.PlaceholderText = "Price";
            price.Size = new Size(742, 57);
            price.TabIndex = 3;
            // 
            // stock
            // 
            stock.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stock.Location = new Point(263, 546);
            stock.Name = "stock";
            stock.PlaceholderText = "Stock";
            stock.Size = new Size(742, 57);
            stock.TabIndex = 4;
            // 
            // save
            // 
            save.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            save.Location = new Point(511, 644);
            save.Name = "save";
            save.Size = new Size(212, 102);
            save.TabIndex = 5;
            save.Text = "save";
            save.UseVisualStyleBackColor = true;
            save.Click += save_Click;
            // 
            // Adding
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1324, 860);
            Controls.Add(save);
            Controls.Add(stock);
            Controls.Add(price);
            Controls.Add(category);
            Controls.Add(name);
            Controls.Add(id);
            Name = "Adding";
            Text = "Adding";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox id;
        private TextBox name;
        private ComboBox category;
        private TextBox price;
        private TextBox stock;
        private Button save;
    }
}