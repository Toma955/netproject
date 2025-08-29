namespace WorldCupWinForms
{
    partial class WorldCupFinalsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.ComboBox ComboBoxGender;
        private System.Windows.Forms.ComboBox ComboBoxTeams;
        private System.Windows.Forms.TextBox TextBoxFifaCode;
        private System.Windows.Forms.Button ButtonLoadMatches;
        private System.Windows.Forms.Panel panelFavoritePlayers;
        private System.Windows.Forms.Panel panelAllPlayers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.ComboBoxGender = new System.Windows.Forms.ComboBox();
            this.ComboBoxTeams = new System.Windows.Forms.ComboBox();
            this.TextBoxFifaCode = new System.Windows.Forms.TextBox();
            this.ButtonLoadMatches = new System.Windows.Forms.Button();
            this.panelFavoritePlayers = new System.Windows.Forms.Panel();
            this.panelAllPlayers = new System.Windows.Forms.Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();

            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 50);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(760, 200);
            this.dataGridView1.TabIndex = 0;

            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(12, 280);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(760, 200);
            this.dataGridView2.TabIndex = 1;

            // 
            // ComboBoxGender
            // 
            this.ComboBoxGender.FormattingEnabled = true;
            this.ComboBoxGender.Items.AddRange(new object[] {
            "men",
            "women"});
            this.ComboBoxGender.Location = new System.Drawing.Point(12, 12);
            this.ComboBoxGender.Name = "ComboBoxGender";
            this.ComboBoxGender.Size = new System.Drawing.Size(121, 23);
            this.ComboBoxGender.TabIndex = 2;
            this.ComboBoxGender.SelectedIndexChanged += new System.EventHandler(this.ComboBoxGender_SelectedIndexChanged);

            // 
            // ComboBoxTeams
            // 
            this.ComboBoxTeams.FormattingEnabled = true;
            this.ComboBoxTeams.Location = new System.Drawing.Point(12, 500);
            this.ComboBoxTeams.Name = "ComboBoxTeams";
            this.ComboBoxTeams.Size = new System.Drawing.Size(121, 23);
            this.ComboBoxTeams.TabIndex = 5;
            this.ComboBoxTeams.SelectedIndexChanged += new System.EventHandler(this.ComboBoxTeams_SelectedIndexChanged);

            // 
            // TextBoxFifaCode
            // 
            this.TextBoxFifaCode.Location = new System.Drawing.Point(150, 12);
            this.TextBoxFifaCode.Name = "TextBoxFifaCode";
            this.TextBoxFifaCode.Size = new System.Drawing.Size(100, 23);
            this.TextBoxFifaCode.TabIndex = 3;

            // 
            // ButtonLoadMatches
            // 
            this.ButtonLoadMatches.Location = new System.Drawing.Point(270, 12);
            this.ButtonLoadMatches.Name = "ButtonLoadMatches";
            this.ButtonLoadMatches.Size = new System.Drawing.Size(75, 23);
            this.ButtonLoadMatches.TabIndex = 4;
            this.ButtonLoadMatches.Text = "Load Matches";
            this.ButtonLoadMatches.UseVisualStyleBackColor = true;
            this.ButtonLoadMatches.Click += new System.EventHandler(this.ButtonLoadMatches_Click);

            // 
            // panelFavoritePlayers
            // 
            this.panelFavoritePlayers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFavoritePlayers.Location = new System.Drawing.Point(12, 520);
            this.panelFavoritePlayers.Name = "panelFavoritePlayers";
            this.panelFavoritePlayers.Size = new System.Drawing.Size(300, 200);
            this.panelFavoritePlayers.TabIndex = 6;

            // 
            // panelAllPlayers
            // 
            this.panelAllPlayers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAllPlayers.Location = new System.Drawing.Point(350, 520);
            this.panelAllPlayers.Name = "panelAllPlayers";
            this.panelAllPlayers.Size = new System.Drawing.Size(300, 200);
            this.panelAllPlayers.TabIndex = 7;

            // 
            // WorldCupFinalsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 761);
            this.Controls.Add(this.panelFavoritePlayers);
            this.Controls.Add(this.panelAllPlayers);
            this.Controls.Add(this.ComboBoxTeams);
            this.Controls.Add(this.ButtonLoadMatches);
            this.Controls.Add(this.TextBoxFifaCode);
            this.Controls.Add(this.ComboBoxGender);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.dataGridView2);
            this.Name = "WorldCupFinalsForm";
            this.Text = "World Cup Finals";
            this.Load += new System.EventHandler(this.WorldCupFinalsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            //
            this.ButtonLoadMatches.Click += new System.EventHandler(this.ButtonLoadMatches_Click);

        }
    }
}
