using CreamInstaller.Components;
using CreamInstaller.Resources;
using System.ComponentModel;
using System.Windows.Forms;

namespace CreamInstaller.Forms
{
    partial class MainForm
    {
        private IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            installButton = new RoundedButton();
            programsGroupBox = new GroupBox();
            gamesHostPanel = new Panel();
            noneFoundLabel = new Label();
            useSmokeAPILayoutPanel = new FlowLayoutPanel();
            useSmokeApiToggle = new ToggleSwitch();
            useSmokeApiLabel = new Label();
            useSmokeAPIHelpButton = new RoundedButton();
            allCheckBoxLayoutPanel = new FlowLayoutPanel();
            allCheckBox = new CheckBox();
            progressTable = new TableLayoutPanel();
            progressBar = new ProgressBar();
            progressLabel = new Label();
            progressLabelGames = new Label();
            progressLabelDLCs = new Label();
            settingsButton = new RoundedButton();
            scanButton = new RoundedButton();
            uninstallButton = new RoundedButton();
            topOptionsTable = new TableLayoutPanel();
            mainLayout = new TableLayoutPanel();
            bottomRowTable = new TableLayoutPanel();
            mainToolTip = new ToolTip();
            mainToolTip.AutoPopDelay = 8000;
            mainToolTip.InitialDelay = 500;
            mainToolTip.ReshowDelay = 100;
            programsGroupBox.SuspendLayout();
            useSmokeAPILayoutPanel.SuspendLayout();
            allCheckBoxLayoutPanel.SuspendLayout();
            progressTable.SuspendLayout();
            bottomRowTable.SuspendLayout();
            mainLayout.SuspendLayout();
            SuspendLayout();
            // 
            // useSmokeAPILayoutPanel
            // 
            useSmokeAPILayoutPanel.AutoSize = true;
            useSmokeAPILayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            useSmokeAPILayoutPanel.Controls.Add(useSmokeApiToggle);
            useSmokeAPILayoutPanel.Controls.Add(useSmokeApiLabel);
            useSmokeAPILayoutPanel.Controls.Add(useSmokeAPIHelpButton);
            useSmokeAPILayoutPanel.Margin = new Padding(0);
            useSmokeAPILayoutPanel.Name = "useSmokeAPILayoutPanel";
            useSmokeAPILayoutPanel.Size = new System.Drawing.Size(250, 22);
            useSmokeAPILayoutPanel.TabIndex = 1006;
            useSmokeAPILayoutPanel.WrapContents = false;
            // 
            // useSmokeApiToggle
            // 
            useSmokeApiToggle.Location = new System.Drawing.Point(0, 0);
            useSmokeApiToggle.Name = "useSmokeApiToggle";
            useSmokeApiToggle.Size = new System.Drawing.Size(44, 22);
            useSmokeApiToggle.TabIndex = 1;
            useSmokeApiToggle.CheckedChanged += OnUseSmokeApiToggleChanged;
            // 
            // useSmokeApiLabel
            // 
            useSmokeApiLabel.AutoSize = true;
            useSmokeApiLabel.Location = new System.Drawing.Point(47, 2);
            useSmokeApiLabel.Margin = new Padding(3, 2, 0, 0);
            useSmokeApiLabel.Name = "useSmokeApiLabel";
            useSmokeApiLabel.Size = new System.Drawing.Size(175, 15);
            useSmokeApiLabel.TabIndex = 3;
            useSmokeApiLabel.Text = "Selected Unlocker: SmokeAPI";
            useSmokeApiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // useSmokeAPIHelpButton
            // 
            useSmokeAPIHelpButton.Enabled = false;
            useSmokeAPIHelpButton.Font = new System.Drawing.Font("Segoe UI", 7F);
            useSmokeAPIHelpButton.Location = new System.Drawing.Point(225, 0);
            useSmokeAPIHelpButton.Margin = new Padding(2, 0, 1, 0);
            useSmokeAPIHelpButton.Name = "useSmokeAPIHelpButton";
            useSmokeAPIHelpButton.Size = new System.Drawing.Size(19, 19);
            useSmokeAPIHelpButton.TabIndex = 2;
            useSmokeAPIHelpButton.Text = "?";
            useSmokeAPIHelpButton.UseVisualStyleBackColor = true;
            useSmokeAPIHelpButton.Click += OnUseSmokeAPIHelpButtonClicked;
            mainToolTip.SetToolTip(useSmokeAPIHelpButton, "Learn more about the SmokeAPI and CreamAPI unlocker engines.");
            mainToolTip.SetToolTip(useSmokeApiToggle, "Switch between SmokeAPI (on) and CreamAPI (off) unlocker engines for Steam and Paradox games.");
            // 
            // allCheckBoxLayoutPanel
            // 
            allCheckBoxLayoutPanel.AutoSize = true;
            allCheckBoxLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            allCheckBoxLayoutPanel.Controls.Add(allCheckBox);
            allCheckBoxLayoutPanel.Margin = new Padding(12, 3, 0, 0);
            allCheckBoxLayoutPanel.Name = "allCheckBoxLayoutPanel";
            allCheckBoxLayoutPanel.Size = new System.Drawing.Size(42, 19);
            allCheckBoxLayoutPanel.TabIndex = 1007;
            allCheckBoxLayoutPanel.WrapContents = false;
            // 
            // allCheckBox
            // 
            allCheckBox.AutoSize = false;
            allCheckBox.Checked = true;
            allCheckBox.CheckState = CheckState.Checked;
            allCheckBox.Enabled = false;
            allCheckBox.FlatStyle = FlatStyle.System;
            allCheckBox.Location = new System.Drawing.Point(2, 0);
            allCheckBox.Margin = new Padding(2, 0, 0, 0);
            allCheckBox.Name = "allCheckBox";
            allCheckBox.Size = new System.Drawing.Size(75, 22);
            allCheckBox.TabIndex = 4;
            allCheckBox.Text = "Select All";
            allCheckBox.CheckedChanged += OnAllCheckBoxChanged;
            // 
            // settingsButton
            // 
            settingsButton.AutoSize = true;
            settingsButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            settingsButton.Location = new System.Drawing.Point(0, 0);
            settingsButton.Name = "settingsButton";
            settingsButton.Size = new System.Drawing.Size(60, 25);
            settingsButton.TabIndex = 10010;
            settingsButton.Text = "Settings";
            settingsButton.UseVisualStyleBackColor = true;
            settingsButton.Click += OnSettingsButtonClick;
            mainToolTip.SetToolTip(settingsButton, "Open application settings.");
            // 
            // topOptionsTable
            // 
            topOptionsTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            topOptionsTable.AutoSize = true;
            topOptionsTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            topOptionsTable.ColumnCount = 4;
            topOptionsTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            topOptionsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            topOptionsTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            topOptionsTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            topOptionsTable.Location = new System.Drawing.Point(12, 12);
            topOptionsTable.Margin = new Padding(0, 0, 0, 6);
            topOptionsTable.Name = "topOptionsTable";
            topOptionsTable.RowCount = 1;
            topOptionsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            topOptionsTable.Size = new System.Drawing.Size(656, 25);
            topOptionsTable.TabIndex = 10009;
            topOptionsTable.Controls.Clear();
            topOptionsTable.Controls.Add(useSmokeAPILayoutPanel, 0, 0);
            topOptionsTable.Controls.Add(allCheckBoxLayoutPanel, 2, 0);
            topOptionsTable.Controls.Add(settingsButton, 3, 0);
            // 
            // programsGroupBox
            // 
            programsGroupBox.Controls.Add(gamesHostPanel);
            programsGroupBox.Dock = DockStyle.Fill;
            programsGroupBox.Location = new System.Drawing.Point(12, 43);
            programsGroupBox.Margin = new Padding(0);
            programsGroupBox.Name = "programsGroupBox";
            programsGroupBox.Size = new System.Drawing.Size(656, 252);
            programsGroupBox.TabIndex = 1000;
            programsGroupBox.TabStop = false;
            programsGroupBox.Text = "Programs && Games";
            programsGroupBox.Enter += programsGroupBox_Enter;
            // 
            // gamesHostPanel
            // 
            gamesHostPanel.Controls.Add(noneFoundLabel);
            gamesHostPanel.Dock = DockStyle.Fill;
            gamesHostPanel.Location = new System.Drawing.Point(3, 19);
            gamesHostPanel.Name = "gamesHostPanel";
            gamesHostPanel.Size = new System.Drawing.Size(650, 230);
            gamesHostPanel.TabIndex = 1001;
            // 
            // noneFoundLabel
            // 
            noneFoundLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            noneFoundLabel.Location = new System.Drawing.Point(0, 0);
            noneFoundLabel.Name = "noneFoundLabel";
            noneFoundLabel.Size = new System.Drawing.Size(650, 230);
            noneFoundLabel.TabIndex = 1003;
            noneFoundLabel.Text = "No applicable programs and/or games found.";
            noneFoundLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            noneFoundLabel.Visible = false;
            // 
            // progressTable
            // 
            progressTable.AutoSize = true;
            progressTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            progressTable.ColumnCount = 2;
            progressTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            progressTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            progressTable.Controls.Add(progressLabel, 0, 0);
            progressTable.Controls.Add(progressLabelGames, 0, 1);
            progressTable.Controls.Add(progressLabelDLCs, 1, 1);
            progressTable.Controls.Add(progressBar, 0, 2);
            // The status line and the progress bar span both columns, so they use the full width.
            // Only the game and DLC counters are split into halves.
            progressTable.SetColumnSpan(progressLabel, 2);
            progressTable.SetColumnSpan(progressBar, 2);
            progressTable.Dock = DockStyle.Fill;
            progressTable.Location = new System.Drawing.Point(12, 295);
            progressTable.Margin = new Padding(0, 7, 0, 7);
            progressTable.Name = "progressTable";
            progressTable.RowCount = 3;
            progressTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            progressTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            progressTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            progressTable.Size = new System.Drawing.Size(656, 73);
            progressTable.TabIndex = 10011;
            progressTable.Visible = false;
            // 
            // progressLabel
            // 
            progressLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressLabel.Location = new System.Drawing.Point(0, 0);
            progressLabel.Margin = new Padding(0);
            progressLabel.Name = "progressLabel";
            progressLabel.Size = new System.Drawing.Size(656, 23);
            progressLabel.TabIndex = 10;
            progressLabel.Text = "Gathering and caching programs . . .";
            progressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressLabelGames
            // 
            progressLabelGames.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressLabelGames.Location = new System.Drawing.Point(0, 26);
            progressLabelGames.Margin = new Padding(0, 3, 6, 0);
            progressLabelGames.Name = "progressLabelGames";
            progressLabelGames.Size = new System.Drawing.Size(319, 18);
            progressLabelGames.TabIndex = 10007;
            progressLabelGames.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressLabelDLCs
            // 
            progressLabelDLCs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressLabelDLCs.Location = new System.Drawing.Point(331, 26);
            progressLabelDLCs.Margin = new Padding(6, 3, 0, 0);
            progressLabelDLCs.Name = "progressLabelDLCs";
            progressLabelDLCs.Size = new System.Drawing.Size(325, 18);
            progressLabelDLCs.TabIndex = 10008;
            progressLabelDLCs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new System.Drawing.Point(0, 50);
            progressBar.Margin = new Padding(0, 6, 0, 0);
            progressBar.Name = "progressBar";
            progressBar.Size = new System.Drawing.Size(656, 23);
            progressBar.TabIndex = 9;
            // 
            // bottomRowTable
            // 
            bottomRowTable.AutoSize = true;
            bottomRowTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bottomRowTable.ColumnCount = 4;
            bottomRowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottomRowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottomRowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottomRowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottomRowTable.Controls.Add(uninstallButton, 0, 0);
            bottomRowTable.Controls.Add(scanButton, 2, 0);
            bottomRowTable.Controls.Add(installButton, 3, 0);
            bottomRowTable.Dock = DockStyle.Fill;
            bottomRowTable.Location = new System.Drawing.Point(12, 382);
            bottomRowTable.Margin = new Padding(0);
            bottomRowTable.Name = "bottomRowTable";
            bottomRowTable.RowCount = 1;
            bottomRowTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bottomRowTable.Size = new System.Drawing.Size(656, 25);
            bottomRowTable.TabIndex = 10012;
            // 
            // uninstallButton
            // 
            uninstallButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            uninstallButton.AutoSize = true;
            uninstallButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            uninstallButton.Enabled = false;
            uninstallButton.Location = new System.Drawing.Point(0, 0);
            uninstallButton.Margin = new Padding(0);
            uninstallButton.Name = "uninstallButton";
            uninstallButton.Padding = new Padding(3, 0, 3, 0);
            uninstallButton.Size = new System.Drawing.Size(174, 25);
            uninstallButton.TabIndex = 10005;
            uninstallButton.Text = "Uninstall Selected";
            uninstallButton.UseVisualStyleBackColor = true;
            uninstallButton.Click += OnUninstall;
            mainToolTip.SetToolTip(uninstallButton, "Remove DLC unlockers from the selected games only.");
            // 
            // scanButton
            // 
            scanButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            scanButton.AutoSize = true;
            scanButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            scanButton.Location = new System.Drawing.Point(450, 0);
            scanButton.Margin = new Padding(0, 0, 6, 0);
            scanButton.Name = "scanButton";
            scanButton.Padding = new Padding(3, 0, 3, 0);
            scanButton.Size = new System.Drawing.Size(85, 25);
            scanButton.TabIndex = 10004;
            scanButton.Text = "Select Games";
            scanButton.UseVisualStyleBackColor = true;
            scanButton.Click += OnScan;
            mainToolTip.SetToolTip(scanButton, "Choose which programs and games to work with, then refresh the DLC list from cache.");
            // 
            // installButton
            // 
            installButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            installButton.AutoSize = true;
            installButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            installButton.Enabled = false;
            installButton.Location = new System.Drawing.Point(541, 0);
            installButton.Margin = new Padding(0);
            installButton.Name = "installButton";
            installButton.Padding = new Padding(3, 0, 3, 0);
            installButton.Size = new System.Drawing.Size(127, 25);
            installButton.TabIndex = 10000;
            installButton.Text = "Generate and Install";
            installButton.UseVisualStyleBackColor = true;
            installButton.Click += OnInstall;
            mainToolTip.SetToolTip(installButton, "Generate DLC unlocker configurations and install them into the selected games.");
            // 
            // mainLayout
            // 
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(topOptionsTable, 0, 0);
            mainLayout.Controls.Add(programsGroupBox, 0, 1);
            mainLayout.Controls.Add(progressTable, 0, 2);
            mainLayout.Controls.Add(bottomRowTable, 0, 3);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new System.Drawing.Point(0, 0);
            mainLayout.Margin = new Padding(0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(12, 12, 12, 10);
            mainLayout.RowCount = 4;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.Size = new System.Drawing.Size(680, 417);
            mainLayout.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(680, 417);
            Controls.Add(mainLayout);
            FormBorderStyle = FormBorderStyle.Sizable;
            HelpButton = true;
            Icon = Properties.Resources.Icon;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = true;
            MinimizeBox = true;
            MinimumSize = new System.Drawing.Size(600, 420);
            Name = "MainForm";
            StartPosition = FormStartPosition.Manual;
            Text = "MainForm";
            Load += OnLoad;
            programsGroupBox.ResumeLayout(false);
            useSmokeAPILayoutPanel.ResumeLayout(false);
            useSmokeAPILayoutPanel.PerformLayout();
            allCheckBoxLayoutPanel.ResumeLayout(false);
            allCheckBoxLayoutPanel.PerformLayout();
            progressTable.ResumeLayout(false);
            progressTable.PerformLayout();
            bottomRowTable.ResumeLayout(false);
            bottomRowTable.PerformLayout();
            mainLayout.ResumeLayout(false);
            mainLayout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RoundedButton installButton;
        private GroupBox programsGroupBox;
        private ProgressBar progressBar;
        private Label progressLabel;
        internal CheckBox allCheckBox;
        private RoundedButton scanButton;
        private Label noneFoundLabel;
        private Panel gamesHostPanel;
        private ToggleSwitch useSmokeApiToggle;
        private Label useSmokeApiLabel;
        private RoundedButton useSmokeAPIHelpButton;
        private FlowLayoutPanel useSmokeAPILayoutPanel;
        private FlowLayoutPanel allCheckBoxLayoutPanel;
        private RoundedButton uninstallButton;
        private Label progressLabelGames;
        private Label progressLabelDLCs;
        private RoundedButton settingsButton;
        private TableLayoutPanel topOptionsTable;
        private TableLayoutPanel progressTable;
        private TableLayoutPanel bottomRowTable;
        private TableLayoutPanel mainLayout;
        private ToolTip mainToolTip;
    }
}
