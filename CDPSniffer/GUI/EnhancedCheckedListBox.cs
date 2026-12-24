namespace CustomCheckedListBox
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Net.NetworkInformation;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using System.Windows.Forms.VisualStyles;
    using CDPSniffer.GUI;
    using SharpPcap;

    public class EnhancedCheckedListBox : CheckedListBox
    {
        private sealed class EnhancedItem(string ifDescription, bool disabled, ICaptureDevice device)
        {
            public string IfDescription { get; } = ifDescription;
            public bool Disabled { get; } = disabled;
            public ICaptureDevice Device { get; } = device;
        }

        public event Action<ICaptureDevice, bool>? InterfaceCheckedChanged;


        public EnhancedCheckedListBox()
        {
            DoubleBuffered = true;
            CheckOnClick = true;

            // Show each interface description next to its checkbox.
            DisplayMember = "IfDescription";

            ItemCheck += InterfaceList_ItemCheck;
        }

        public void Add(string description, ICaptureDevice device, bool isChecked, bool isDisabled)
        {
            EnhancedItem eitem = new EnhancedItem(description, isDisabled, device);
            Items.Add(eitem, isChecked);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            object item = Items[e.Index];
            EnhancedItem eitem = (EnhancedItem)item;

            if (eitem.Disabled)
            {
                // Preserve the checked state while rendering the disabled checkbox.
                CheckBoxState state = CheckBoxState.UncheckedDisabled;
                if (GetItemChecked(e.Index))
                {
                    state = CheckBoxState.CheckedDisabled;
                }

                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                    e = new DrawItemEventArgs(e.Graphics,
                    e.Font,
                    e.Bounds,
                    e.Index,
                    e.State ^ DrawItemState.Selected,
                    e.ForeColor,
                    SystemColors.Control);

                e.DrawBackground();

                Size glyphSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, state);
                CheckBoxRenderer.DrawCheckBox(e.Graphics,
                    new Point(e.Bounds.X + 1, e.Bounds.Y + 1),
                    new Rectangle(
                        new Point(e.Bounds.X + glyphSize.Width + 3, e.Bounds.Y),
                        new Size(e.Bounds.Width - glyphSize.Width, e.Bounds.Height)),
                    GetItemText(item),
                    e.Font,
                    TextFormatFlags.Left,
                    false,
                    state);

                e.DrawFocusRectangle();
            }
            else
            {
                base.OnDrawItem(e);
            }
        }

        /// <summary>
        /// Adds an interface and disables it if it cannot capture Ethernet frames.
        /// </summary>
        /// <param name="device">The capture interface to add.</param>
        public void AddInterface(ICaptureDevice device)
        {
            var nics = NetworkInterface.GetAllNetworkInterfaces();

            if (device.Description != null)
            {
                try
                {
                    device.Open();

                    if (device.LinkType == PacketDotNet.LinkLayers.Ethernet)
                    {
                        var nicStatus = nics.Single(n => n.Id.Equals(Regex.Match(device.Name, @"({[0-9A-F\-]+})").Value)).OperationalStatus;
                        // Select interfaces that are currently up by default.
                        if (nicStatus == OperationalStatus.Up)
                            this.Add(device.Description, device, true, false);
                        else
                            this.Add(device.Description, device, false, false);
                    }
                    else
                        // Disable interfaces that do not support Ethernet.
                        this.Add(device.Description, device, false, true);

                    device.Close();
                }
                catch (System.Exception)
                {
                    // Disable interfaces that could not be opened.
                    this.Add(device.Description, device, false, true);
                }
            }
            else
            {
                // A device without a description cannot be selected reliably.
                this.Add("Device without description", device, false, true);
            }
        }

        protected override void Sort()
        {
            if (Items.Count > 1)
            {
                List<EnhancedItem> enabledItems = Items.OfType<EnhancedItem>().Where(ei => !ei.Disabled)
                    .OrderBy(o => o.IfDescription).ToList();
                List<EnhancedItem> disabledItems = Items.OfType<EnhancedItem>().Where(ei => ei.Disabled)
                    .OrderBy(o => o.IfDescription).ToList();

                // Save checked items before reordering the list.
                object[] ch = new object[CheckedItems.Count];
                CheckedItems.CopyTo(ch, 0);

                int item = 0;

                for (int i = 0; i < enabledItems.Count; i++, item++)
                {
                    Items[item] = enabledItems[i];
                    SetItemChecked(item, ch.Contains(Items[item]));
                }

                for (int i = 0; i < disabledItems.Count; i++, item++)
                {
                    Items[item] = disabledItems[i];
                    SetItemChecked(item, false);
                }
            }
        }

        public List<KeyValuePair<ICaptureDevice, bool>> GetEnabledInterfaces()
        {
            var enabledWithState = new List<KeyValuePair<ICaptureDevice, bool>>();

            // Return each enabled interface with its current checkbox state.
            foreach (EnhancedItem item in Items)
            {
                if (!item.Disabled)
                {
                    ICaptureDevice device = item.Device;
                    bool isChecked = GetItemChecked(Items.IndexOf(item));
                    enabledWithState.Add(new KeyValuePair<ICaptureDevice, bool>(device, isChecked));
                }
            }

            return enabledWithState;
        }

        private void InterfaceList_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            object item = this.Items[e.Index];
            EnhancedItem eitem = (EnhancedItem)item;

            if (eitem.Disabled && e.CurrentValue == CheckState.Unchecked)
            {
                // Prevent changes to disabled items.
                e.NewValue = e.CurrentValue;
            }
            else
            {
                InterfaceCheckedChanged?.Invoke(eitem.Device, e.NewValue == CheckState.Checked);
            }
        }
    }
}
