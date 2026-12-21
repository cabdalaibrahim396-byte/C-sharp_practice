namespace sqlcomand_build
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
            this.lblitemid = new System.Windows.Forms.Label();
            this.lblprisce = new System.Windows.Forms.Label();
            this.lblquantity = new System.Windows.Forms.Label();
            this.lblitemname = new System.Windows.Forms.Label();
            this.txtid = new System.Windows.Forms.TextBox();
            this.txtuantity = new System.Windows.Forms.TextBox();
            this.txtprice = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.lbldelate = new System.Windows.Forms.Button();
            this.lblupdate = new System.Windows.Forms.Button();
            this.btnread = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblitemid
            // 
            this.lblitemid.AutoSize = true;
            this.lblitemid.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblitemid.Location = new System.Drawing.Point(25, 52);
            this.lblitemid.Name = "lblitemid";
            this.lblitemid.Size = new System.Drawing.Size(59, 16);
            this.lblitemid.TabIndex = 0;
            this.lblitemid.Text = "Item ID ";
            // 
            // lblprisce
            // 
            this.lblprisce.AutoSize = true;
            this.lblprisce.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprisce.Location = new System.Drawing.Point(25, 153);
            this.lblprisce.Name = "lblprisce";
            this.lblprisce.Size = new System.Drawing.Size(80, 16);
            this.lblprisce.TabIndex = 1;
            this.lblprisce.Text = "Item  Price";
            // 
            // lblquantity
            // 
            this.lblquantity.AutoSize = true;
            this.lblquantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblquantity.Location = new System.Drawing.Point(25, 199);
            this.lblquantity.Name = "lblquantity";
            this.lblquantity.Size = new System.Drawing.Size(96, 16);
            this.lblquantity.TabIndex = 2;
            this.lblquantity.Text = "Item Quantity";
            // 
            // lblitemname
            // 
            this.lblitemname.AutoSize = true;
            this.lblitemname.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblitemname.Location = new System.Drawing.Point(25, 110);
            this.lblitemname.Name = "lblitemname";
            this.lblitemname.Size = new System.Drawing.Size(85, 16);
            this.lblitemname.TabIndex = 3;
            this.lblitemname.Text = "Item Name ";
            this.lblitemname.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(178, 52);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(279, 22);
            this.txtid.TabIndex = 4;
            // 
            // txtuantity
            // 
            this.txtuantity.Location = new System.Drawing.Point(178, 193);
            this.txtuantity.Name = "txtuantity";
            this.txtuantity.Size = new System.Drawing.Size(279, 22);
            this.txtuantity.TabIndex = 5;
            // 
            // txtprice
            // 
            this.txtprice.Location = new System.Drawing.Point(178, 147);
            this.txtprice.Name = "txtprice";
            this.txtprice.Size = new System.Drawing.Size(279, 22);
            this.txtprice.TabIndex = 6;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(178, 104);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(279, 22);
            this.txtname.TabIndex = 7;
            // 
            // btnadd
            // 
            this.btnadd.Location = new System.Drawing.Point(93, 308);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(75, 37);
            this.btnadd.TabIndex = 8;
            this.btnadd.Text = "ADD";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // lbldelate
            // 
            this.lbldelate.Location = new System.Drawing.Point(454, 308);
            this.lbldelate.Name = "lbldelate";
            this.lbldelate.Size = new System.Drawing.Size(75, 37);
            this.lbldelate.TabIndex = 9;
            this.lbldelate.Text = "DELETE";
            this.lbldelate.UseVisualStyleBackColor = true;
            this.lbldelate.Click += new System.EventHandler(this.lbldelate_Click);
            // 
            // lblupdate
            // 
            this.lblupdate.Location = new System.Drawing.Point(341, 308);
            this.lblupdate.Name = "lblupdate";
            this.lblupdate.Size = new System.Drawing.Size(75, 37);
            this.lblupdate.TabIndex = 10;
            this.lblupdate.Text = "UPDATE";
            this.lblupdate.UseVisualStyleBackColor = true;
            this.lblupdate.Click += new System.EventHandler(this.lblupdate_Click);
            // 
            // btnread
            // 
            this.btnread.Location = new System.Drawing.Point(226, 308);
            this.btnread.Name = "btnread";
            this.btnread.Size = new System.Drawing.Size(75, 37);
            this.btnread.TabIndex = 11;
            this.btnread.Text = "READ";
            this.btnread.UseVisualStyleBackColor = true;
            this.btnread.Click += new System.EventHandler(this.btnread_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(28, 433);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(689, 150);
            this.dataGridView1.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 701);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnread);
            this.Controls.Add(this.lblupdate);
            this.Controls.Add(this.lbldelate);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.txtprice);
            this.Controls.Add(this.txtuantity);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.lblitemname);
            this.Controls.Add(this.lblquantity);
            this.Controls.Add(this.lblprisce);
            this.Controls.Add(this.lblitemid);
            this.Name = "Form1";
            this.Text = "`";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblitemid;
        private System.Windows.Forms.Label lblprisce;
        private System.Windows.Forms.Label lblquantity;
        private System.Windows.Forms.Label lblitemname;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.TextBox txtuantity;
        private System.Windows.Forms.TextBox txtprice;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button lbldelate;
        private System.Windows.Forms.Button lblupdate;
        private System.Windows.Forms.Button btnread;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

