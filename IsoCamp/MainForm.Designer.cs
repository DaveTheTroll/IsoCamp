namespace IsoCamp
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            openFileDialog = new OpenFileDialog();
            statusStrip = new StatusStrip();
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            selectToolStripMenuItem = new ToolStripMenuItem();
            layerToolStripMenuItem = new ToolStripMenuItem();
            cHILDToolStripMenuItem1 = new ToolStripMenuItem();
            propertyGrid = new PropertyGrid();
            splitContainer = new SplitContainer();
            isoMap = new IsoMap();
            menuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            SuspendLayout();
            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "JSON File(*.json)|*.json|All Files|*.*";
            openFileDialog.Title = "Open Tent Data";
            // 
            // statusStrip
            // 
            statusStrip.Location = new Point(0, 593);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(849, 22);
            statusStrip.TabIndex = 0;
            statusStrip.Text = "statusStrip1";
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, selectToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(849, 24);
            menuStrip.TabIndex = 1;
            menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(112, 22);
            openToolStripMenuItem.Text = "&Open...";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // selectToolStripMenuItem
            // 
            selectToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { layerToolStripMenuItem });
            selectToolStripMenuItem.Name = "selectToolStripMenuItem";
            selectToolStripMenuItem.Size = new Size(50, 20);
            selectToolStripMenuItem.Text = "&Select";
            // 
            // layerToolStripMenuItem
            // 
            layerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cHILDToolStripMenuItem1 });
            layerToolStripMenuItem.Name = "layerToolStripMenuItem";
            layerToolStripMenuItem.Size = new Size(180, 22);
            layerToolStripMenuItem.Text = "&Layer";
            // 
            // cHILDToolStripMenuItem1
            // 
            cHILDToolStripMenuItem1.Name = "cHILDToolStripMenuItem1";
            cHILDToolStripMenuItem1.Size = new Size(180, 22);
            cHILDToolStripMenuItem1.Text = "-";
            // 
            // propertyGrid
            // 
            propertyGrid.BackColor = SystemColors.Control;
            propertyGrid.Dock = DockStyle.Fill;
            propertyGrid.Location = new Point(0, 0);
            propertyGrid.Name = "propertyGrid";
            propertyGrid.Size = new Size(283, 569);
            propertyGrid.TabIndex = 2;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 24);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(propertyGrid);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(isoMap);
            splitContainer.Size = new Size(849, 569);
            splitContainer.SplitterDistance = 283;
            splitContainer.TabIndex = 3;
            // 
            // isoMap
            // 
            isoMap.Camp = null;
            isoMap.Dock = DockStyle.Fill;
            isoMap.Location = new Point(0, 0);
            isoMap.Name = "isoMap";
            isoMap.Offset = (PointF)resources.GetObject("isoMap.Offset");
            isoMap.Size = new Size(562, 569);
            isoMap.TabIndex = 0;
            isoMap.Zoom = 0.01F;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(849, 615);
            Controls.Add(splitContainer);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            Text = "IsoCamp";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialog;
        private StatusStrip statusStrip;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private PropertyGrid propertyGrid;
        private SplitContainer splitContainer;
        private IsoMap isoMap;
        private ToolStripMenuItem selectToolStripMenuItem;
        private ToolStripMenuItem layerToolStripMenuItem;
        private ToolStripMenuItem cHILDToolStripMenuItem1;
    }
}
