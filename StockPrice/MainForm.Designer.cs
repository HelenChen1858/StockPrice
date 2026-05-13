namespace StockPrice
{
    partial class MainForm
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbSestemName = new System.Windows.Forms.Label();
            this.lbTime = new System.Windows.Forms.Label();
            this.trackBarUpdateRate = new System.Windows.Forms.TrackBar();
            this.lbUpdateRate = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.StockCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StockName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Change = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChangePercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbMsg = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarUpdateRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbSestemName
            // 
            this.lbSestemName.AutoSize = true;
            this.lbSestemName.Font = new System.Drawing.Font("微軟正黑體", 15F, System.Drawing.FontStyle.Bold);
            this.lbSestemName.Location = new System.Drawing.Point(38, 27);
            this.lbSestemName.Name = "lbSestemName";
            this.lbSestemName.Size = new System.Drawing.Size(262, 50);
            this.lbSestemName.TabIndex = 0;
            this.lbSestemName.Text = "台股即時報價";
            // 
            // lbTime
            // 
            this.lbTime.AutoSize = true;
            this.lbTime.Location = new System.Drawing.Point(336, 40);
            this.lbTime.Name = "lbTime";
            this.lbTime.Size = new System.Drawing.Size(106, 24);
            this.lbTime.TabIndex = 3;
            this.lbTime.Text = "現在時間";
            // 
            // trackBarUpdateRate
            // 
            this.trackBarUpdateRate.Location = new System.Drawing.Point(257, 98);
            this.trackBarUpdateRate.Name = "trackBarUpdateRate";
            this.trackBarUpdateRate.Size = new System.Drawing.Size(589, 90);
            this.trackBarUpdateRate.TabIndex = 6;
            // 
            // lbUpdateRate
            // 
            this.lbUpdateRate.AutoSize = true;
            this.lbUpdateRate.Location = new System.Drawing.Point(43, 98);
            this.lbUpdateRate.Name = "lbUpdateRate";
            this.lbUpdateRate.Size = new System.Drawing.Size(208, 24);
            this.lbUpdateRate.TabIndex = 7;
            this.lbUpdateRate.Text = "UI刷新頻率: 200 ms";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeight = 34;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.StockCode,
            this.StockName,
            this.Price,
            this.Change,
            this.ChangePercent});
            this.dataGridView1.Location = new System.Drawing.Point(12, 175);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1449, 566);
            this.dataGridView1.TabIndex = 8;
            // 
            // StockCode
            // 
            this.StockCode.DataPropertyName = "StockCode";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.StockCode.DefaultCellStyle = dataGridViewCellStyle1;
            this.StockCode.FillWeight = 8F;
            this.StockCode.HeaderText = "代號";
            this.StockCode.MinimumWidth = 10;
            this.StockCode.Name = "StockCode";
            this.StockCode.ReadOnly = true;
            this.StockCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // StockName
            // 
            this.StockName.DataPropertyName = "StockName";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.StockName.DefaultCellStyle = dataGridViewCellStyle2;
            this.StockName.FillWeight = 15F;
            this.StockName.HeaderText = "股票名稱";
            this.StockName.MinimumWidth = 10;
            this.StockName.Name = "StockName";
            this.StockName.ReadOnly = true;
            this.StockName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Price
            // 
            this.Price.DataPropertyName = "Price";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Price.DefaultCellStyle = dataGridViewCellStyle3;
            this.Price.FillWeight = 11F;
            this.Price.HeaderText = "成交價";
            this.Price.MinimumWidth = 10;
            this.Price.Name = "Price";
            this.Price.ReadOnly = true;
            this.Price.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Change
            // 
            this.Change.DataPropertyName = "Change";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Change.DefaultCellStyle = dataGridViewCellStyle4;
            this.Change.FillWeight = 10F;
            this.Change.HeaderText = "漲跌";
            this.Change.MinimumWidth = 10;
            this.Change.Name = "Change";
            this.Change.ReadOnly = true;
            this.Change.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ChangePercent
            // 
            this.ChangePercent.DataPropertyName = "ChangePercent";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.ChangePercent.DefaultCellStyle = dataGridViewCellStyle5;
            this.ChangePercent.FillWeight = 12F;
            this.ChangePercent.HeaderText = "漲跌幅%";
            this.ChangePercent.MinimumWidth = 10;
            this.ChangePercent.Name = "ChangePercent";
            this.ChangePercent.ReadOnly = true;
            this.ChangePercent.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lbMsg
            // 
            this.lbMsg.AutoSize = true;
            this.lbMsg.Location = new System.Drawing.Point(853, 98);
            this.lbMsg.Name = "lbMsg";
            this.lbMsg.Size = new System.Drawing.Size(194, 24);
            this.lbMsg.TabIndex = 9;
            this.lbMsg.Text = "( 10 ms ~ 3000 ms )";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1473, 753);
            this.Controls.Add(this.lbMsg);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lbUpdateRate);
            this.Controls.Add(this.trackBarUpdateRate);
            this.Controls.Add(this.lbTime);
            this.Controls.Add(this.lbSestemName);
            this.Name = "MainForm";
            this.Text = "台股即時報價系統";
            ((System.ComponentModel.ISupportInitialize)(this.trackBarUpdateRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbSestemName;
        private System.Windows.Forms.Label lbTime;
        private System.Windows.Forms.TrackBar trackBarUpdateRate;
        private System.Windows.Forms.Label lbUpdateRate;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn StockCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn StockName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Change;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChangePercent;
        private System.Windows.Forms.Label lbMsg;
    }
}
