using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace UnifiedWinForms
{
    /// <summary>
    /// Shared light theme for all embedded applications.
    /// Styling is presentation-only and does not change calculation methods or handlers.
    /// </summary>
    internal static class UiTheme
    {
        private static readonly Color White = Color.White;
        private static readonly Color Surface = Color.FromArgb(248, 250, 252);
        private static readonly Color Text = Color.FromArgb(38, 48, 64);
        private static readonly Color MutedText = Color.FromArgb(105, 112, 124);
        private static readonly Color Border = Color.FromArgb(218, 224, 232);
        private static readonly Color Accent = Color.FromArgb(48, 105, 166);
        private static readonly Color AccentSurface = Color.FromArgb(239, 246, 253);
        private static readonly Color Selection = Color.FromArgb(218, 234, 250);
        private static readonly Dictionary<string, Font> Fonts = new Dictionary<string, Font>();

        public static void Apply(Control root)
        {
            if (root == null) return;

            ApplyControl(root);
            root.ControlAdded -= ChildControlAdded;
            root.ControlAdded += ChildControlAdded;

            for (int i = 0; i < root.Controls.Count; i++)
                Apply(root.Controls[i]);

            ToolStrip strip = root as ToolStrip;
            if (strip != null)
                ApplyToolStrip(strip);
        }

        private static void ChildControlAdded(object sender, ControlEventArgs e)
        {
            Apply(e.Control);
        }

        private static void ApplyControl(Control control)
        {
            control.Font = GetFont(control.Font == null ? 9F : control.Font.Size,
                control.Font == null ? FontStyle.Regular : control.Font.Style);

            Form form = control as Form;
            if (form != null)
            {
                form.BackColor = White;
                form.ForeColor = Text;
                return;
            }

            DataGridView grid = control as DataGridView;
            if (grid != null)
            {
                ApplyGrid(grid);
                return;
            }

            Button button = control as Button;
            if (button != null)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.UseVisualStyleBackColor = false;
                button.BackColor = AccentSurface;
                button.ForeColor = Accent;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 239, 250);
                button.FlatAppearance.MouseDownBackColor = Selection;
                return;
            }

            TextBoxBase textBox = control as TextBoxBase;
            if (textBox != null)
            {
                textBox.BackColor = White;
                textBox.ForeColor = Text;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                return;
            }

            ComboBox combo = control as ComboBox;
            if (combo != null)
            {
                combo.BackColor = White;
                combo.ForeColor = Text;
                combo.FlatStyle = FlatStyle.Flat;
                return;
            }

            ListBox list = control as ListBox;
            if (list != null)
            {
                list.BackColor = White;
                list.ForeColor = Text;
                list.BorderStyle = BorderStyle.FixedSingle;
                return;
            }

            Label label = control as Label;
            if (label != null)
            {
                if (!IsSemanticColor(label.ForeColor) && !IsMutedColor(label.ForeColor))
                    label.ForeColor = Text;
                label.BackColor = label.BorderStyle == BorderStyle.None
                    ? Color.Transparent
                    : Surface;
                return;
            }

            if (control is CheckBox || control is RadioButton)
            {
                control.ForeColor = Text;
                control.BackColor = Color.Transparent;
                return;
            }

            if (control is TabControl || control is TabPage ||
                control is Panel || control is TableLayoutPanel ||
                control is FlowLayoutPanel || control is GroupBox)
            {
                control.BackColor = White;
                control.ForeColor = Text;
            }

            SplitContainer split = control as SplitContainer;
            if (split != null)
            {
                split.BackColor = White;
                split.Panel1.BackColor = White;
                split.Panel2.BackColor = White;
                split.SplitterWidth = Math.Max(5, split.SplitterWidth);
                return;
            }

            ToolStrip toolStrip = control as ToolStrip;
            if (toolStrip != null)
                ApplyToolStrip(toolStrip);
        }

        private static void ApplyGrid(DataGridView grid)
        {
            grid.BackgroundColor = White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Surface;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;
            grid.ColumnHeadersDefaultCellStyle.Font = GetFont(9F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = White;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = Selection;
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.DefaultCellStyle.Font = GetFont(9F, FontStyle.Regular);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Text;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Selection;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Text;
            grid.RowHeadersDefaultCellStyle.BackColor = Surface;
            grid.RowHeadersDefaultCellStyle.ForeColor = Text;
        }

        private static void ApplyToolStrip(ToolStrip strip)
        {
            strip.BackColor = White;
            strip.ForeColor = Text;
            strip.Font = GetFont(9F, FontStyle.Regular);
            strip.RenderMode = ToolStripRenderMode.System;

            MenuStrip menu = strip as MenuStrip;
            if (menu != null)
                menu.GripStyle = ToolStripGripStyle.Hidden;

            strip.ItemAdded -= ToolStripItemAdded;
            strip.ItemAdded += ToolStripItemAdded;

            foreach (ToolStripItem item in strip.Items)
                ApplyToolStripItem(item);
        }

        private static void ToolStripItemAdded(object sender, ToolStripItemEventArgs e)
        {
            ApplyToolStripItem(e.Item);
        }

        private static void ApplyToolStripItem(ToolStripItem item)
        {
            if (!IsSemanticColor(item.ForeColor) && !IsMutedColor(item.ForeColor))
                item.ForeColor = Text;
            item.BackColor = White;
            item.Font = GetFont(9F, FontStyle.Regular);

            ToolStripDropDownItem dropDownItem = item as ToolStripDropDownItem;
            if (dropDownItem == null) return;

            ToolStripDropDown dropDown = dropDownItem.DropDown;
            dropDown.BackColor = White;
            dropDown.ForeColor = Text;
            dropDown.Font = GetFont(9F, FontStyle.Regular);
            dropDown.RenderMode = ToolStripRenderMode.System;
            dropDown.ItemAdded -= ToolStripItemAdded;
            dropDown.ItemAdded += ToolStripItemAdded;

            foreach (ToolStripItem child in dropDown.Items)
                ApplyToolStripItem(child);
        }

        private static bool IsMutedColor(Color color)
        {
            int value = color.ToArgb();
            return value == MutedText.ToArgb() ||
                   value == Color.DimGray.ToArgb() ||
                   value == Color.Gray.ToArgb() ||
                   value == Color.FromArgb(105, 111, 117).ToArgb() ||
                   value == Color.FromArgb(95, 101, 108).ToArgb() ||
                   value == Color.FromArgb(60, 65, 70).ToArgb();
        }

        private static bool IsSemanticColor(Color color)
        {
            int value = color.ToArgb();
            return value == Color.DarkRed.ToArgb() ||
                   value == Color.Firebrick.ToArgb() ||
                   value == Color.DarkGreen.ToArgb() ||
                   value == Color.DarkOrange.ToArgb() ||
                   value == Color.DarkGoldenrod.ToArgb() ||
                   value == Color.MidnightBlue.ToArgb() ||
                   value == Color.DarkBlue.ToArgb();
        }

        private static Font GetFont(float size, FontStyle style)
        {
            if (size <= 0F) size = 9F;
            string key = size.ToString("0.##", CultureInfo.InvariantCulture) + ":" + ((int)style);
            Font font;
            if (!Fonts.TryGetValue(key, out font))
            {
                font = new Font(SystemFonts.MessageBoxFont.FontFamily, size, style, GraphicsUnit.Point);
                Fonts.Add(key, font);
            }
            return font;
        }
    }
}
