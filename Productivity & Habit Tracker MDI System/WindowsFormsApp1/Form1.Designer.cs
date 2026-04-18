namespace WindowsFormsApp1
{
    partial class Form1
    {
        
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

       
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dailyPlannerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.habitTrackerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.notesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.focusTimerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonDashboard = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonDaily = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonHabit = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonNotes = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonTimer = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
         
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuItem,
            this.windowToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
           
            this.dashboardToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dailyPlannerToolStripMenuItem,
            this.habitTrackerToolStripMenuItem,
            this.notesToolStripMenuItem,
            this.focusTimerToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            this.dashboardToolStripMenuItem.Size = new System.Drawing.Size(96, 24);
            this.dashboardToolStripMenuItem.Text = "Dashboard";
           
            this.dailyPlannerToolStripMenuItem.Name = "dailyPlannerToolStripMenuItem";
            this.dailyPlannerToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.dailyPlannerToolStripMenuItem.Text = "Daily Planner";
            this.dailyPlannerToolStripMenuItem.Click += new System.EventHandler(this.dailyPlannerToolStripMenuItem_Click);
          
            this.habitTrackerToolStripMenuItem.Name = "habitTrackerToolStripMenuItem";
            this.habitTrackerToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.habitTrackerToolStripMenuItem.Text = "Habit Tracker";
            this.habitTrackerToolStripMenuItem.Click += new System.EventHandler(this.habitTrackerToolStripMenuItem_Click);
           
            this.notesToolStripMenuItem.Name = "notesToolStripMenuItem";
            this.notesToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.notesToolStripMenuItem.Text = "Notes";
            this.notesToolStripMenuItem.Click += new System.EventHandler(this.notesToolStripMenuItem_Click);
          
            this.focusTimerToolStripMenuItem.Name = "focusTimerToolStripMenuItem";
            this.focusTimerToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.focusTimerToolStripMenuItem.Text = "Focus Timer";
            this.focusTimerToolStripMenuItem.Click += new System.EventHandler(this.focusTimerToolStripMenuItem_Click);
            
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            
            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cascadeToolStripMenuItem,
            this.tileHorizontalToolStripMenuItem,
            this.tileVerticalToolStripMenuItem});
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.windowToolStripMenuItem.Text = "Window";
            
            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);
           
            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);
            
            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);
            
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(55, 24);
            this.helpToolStripMenuItem.Text = "Help";
           
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
      
           
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonDashboard,
            this.toolStripButtonDaily,
            this.toolStripButtonHabit,
            this.toolStripButtonNotes,
            this.toolStripButtonTimer});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 27);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            
            this.toolStripButtonDashboard.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonDashboard.Name = "toolStripButtonDashboard";
            this.toolStripButtonDashboard.Size = new System.Drawing.Size(86, 24);
            this.toolStripButtonDashboard.Text = "Dashboard";
            this.toolStripButtonDashboard.Click += new System.EventHandler(this.dashboardToolStripMenuItem_Click);
            
            this.toolStripButtonDaily.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonDaily.Name = "toolStripButtonDaily";
            this.toolStripButtonDaily.Size = new System.Drawing.Size(100, 24);
            this.toolStripButtonDaily.Text = "Daily Planner";
            this.toolStripButtonDaily.Click += new System.EventHandler(this.dailyPlannerToolStripMenuItem_Click);
            
            this.toolStripButtonHabit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonHabit.Name = "toolStripButtonHabit";
            this.toolStripButtonHabit.Size = new System.Drawing.Size(101, 24);
            this.toolStripButtonHabit.Text = "Habit Tracker";
            this.toolStripButtonHabit.Click += new System.EventHandler(this.habitTrackerToolStripMenuItem_Click);
            
            this.toolStripButtonNotes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonNotes.Name = "toolStripButtonNotes";
            this.toolStripButtonNotes.Size = new System.Drawing.Size(52, 24);
            this.toolStripButtonNotes.Text = "Notes";
            this.toolStripButtonNotes.Click += new System.EventHandler(this.notesToolStripMenuItem_Click);
         
            this.toolStripButtonTimer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonTimer.Name = "toolStripButtonTimer";
            this.toolStripButtonTimer.Size = new System.Drawing.Size(92, 24);
            this.toolStripButtonTimer.Text = "Focus Timer";
            this.toolStripButtonTimer.Click += new System.EventHandler(this.focusTimerToolStripMenuItem_Click);
       
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Productivity & Habit Tracker MDI System";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dailyPlannerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem habitTrackerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem notesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem focusTimerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButtonDashboard;
        private System.Windows.Forms.ToolStripButton toolStripButtonDaily;
        private System.Windows.Forms.ToolStripButton toolStripButtonHabit;
        private System.Windows.Forms.ToolStripButton toolStripButtonNotes;
        private System.Windows.Forms.ToolStripButton toolStripButtonTimer;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        #endregion
    }
}

