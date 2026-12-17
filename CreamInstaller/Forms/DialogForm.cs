using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using CreamInstaller.Components;

namespace CreamInstaller.Forms;

internal sealed partial class DialogForm : CustomForm
{
    /// <summary>Returned when the user asks for an exclusion of the blocked file.</summary>
    internal const DialogResult FileExclusionResult = DialogResult.Yes;

    /// <summary>Returned when the user asks for an exclusion of the folder that holds the file.</summary>
    internal const DialogResult FolderExclusionResult = DialogResult.Retry;

    internal DialogForm(IWin32Window owner) : base(owner) => InitializeComponent();

    internal DialogResult Show(Icon descriptionIcon, string descriptionText, string acceptButtonText = "OK",
        string cancelButtonText = null,
        string customFormText = null, Icon customFormIcon = null,
        string fileExclusionButtonText = null, string folderExclusionButtonText = null,
        int descriptionMaximumWidth = 0)
    {
        descriptionIcon ??= Icon;
        icon.Image = descriptionIcon?.ToBitmap();
        List<LinkLabel.Link> links = [];
        for (int i = 0; i < descriptionText.Length; i++)
            if (descriptionText[i] == '[')
            {
                int textLeft = descriptionText.IndexOf('[', i);
                int textRight = descriptionText.IndexOf(']', textLeft == -1 ? i : textLeft);
                int linkLeft = descriptionText.IndexOf('(', textRight == -1 ? i : textRight);
                int linkRight = descriptionText.IndexOf(')', linkLeft == -1 ? i : linkLeft);
                if (textLeft == -1 || textRight != linkLeft - 1 || linkRight == -1)
                    continue;
                string text = descriptionText[(textLeft + 1)..textRight];
                string link = descriptionText[(linkLeft + 1)..linkRight];
                if (string.IsNullOrWhiteSpace(link))
                    link = text;
                descriptionText = descriptionText.Remove(i, linkRight + 1 - i).Insert(i, text);
                links.Add(new(i, text.Length, link));
            }

        ApplyDescription(descriptionText, descriptionMaximumWidth);
        acceptButton.Text = acceptButtonText;
        if (cancelButtonText is null)
        {
            cancelButton.Enabled = false;
            cancelButton.Visible = false;
        }
        else
            cancelButton.Text = cancelButtonText;

        if (fileExclusionButtonText is null)
        {
            fileExclusionButton.Enabled = false;
            fileExclusionButton.Visible = false;
        }
        else
        {
            fileExclusionButton.Text = fileExclusionButtonText;
            fileExclusionButton.Enabled = true;
            fileExclusionButton.Visible = true;
        }

        if (folderExclusionButtonText is null)
        {
            folderExclusionButton.Enabled = false;
            folderExclusionButton.Visible = false;
        }
        else
        {
            folderExclusionButton.Text = folderExclusionButtonText;
            folderExclusionButton.Enabled = true;
            folderExclusionButton.Visible = true;
        }

        if (customFormText is not null)
            Text = customFormText;
        else
        {
            OnResize(null, null);
            Resize += OnResize;
        }

        if (customFormIcon is not null)
            Icon = customFormIcon;
        if (links.Count < 1)
            return ShowDialog();
        foreach (LinkLabel.Link link in links)
            _ = descriptionLabel.Links.Add(link);
        descriptionLabel.LinkClicked += (s, e) =>
        {
            if (e.Link != null)
                _ = Process.Start(new ProcessStartInfo((string)e.Link.LinkData) { UseShellExecute = true });
        };
        return ShowDialog();
    }

    /// <summary>
    /// Puts the description in the dialog. A maximum width wraps the text instead of stretching the
    /// dialog across the screen, and the dialog is grown so nothing is cut off.
    /// </summary>
    internal void ApplyDescription(string descriptionText, int descriptionMaximumWidth = 0)
    {
        descriptionLabel.Text = descriptionText;
        if (descriptionMaximumWidth <= 0)
            return;
        descriptionLabel.MaximumSize = new Size(descriptionMaximumWidth, 0);
        descriptionLabel.PerformLayout();
        Size = GetPreferredSize(Size.Empty);
    }

    private void OnResize(object s, EventArgs e)
        => Text = TextRenderer.MeasureText(Program.ApplicationName, Font).Width > Size.Width - 100
            ? TextRenderer.MeasureText(Program.ApplicationNameShort, Font).Width > Size.Width - 100
                ? Program.Name
                : Program.ApplicationNameShort
            : Program.ApplicationName;
}