using CoordinateSharp;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace IsoCamp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            //Coordinate here = new Coordinate(52.653073, -1.133859);
            //Coordinate space = new Coordinate(52.653657, -1.131620);
        }

        Camp? camp;
        void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string contents = File.ReadAllText(openFileDialog.FileName);
                camp = JsonSerializer.Deserialize<Camp>(contents);
                propertyGrid.SelectedObject = camp;
                isoMap.Camp = camp;
                UpdateLayerMenu();
            }
        }

        void UpdateLayerMenu()
        {
            List<Layer>? layers = camp?.Layers;
            if (layers != null)
            {
                Dictionary<string, bool> layerSelected = new Dictionary<string, bool>();
                foreach(ToolStripMenuItem item in layerToolStripMenuItem.DropDownItems)
                {
                    layerSelected[item.Text] = item.Checked;
                }
                layerToolStripMenuItem.DropDownItems.Clear();
                foreach (Layer layer in layers)
                {
                    ToolStripMenuItem item = new ToolStripMenuItem(layer.Name);
                    item.Tag = layer.Id;
                    item.CheckOnClick = true;
                    bool selected = false;
                    layerSelected.TryGetValue(layer.Name, out selected);
                    item.Checked = selected;
                    item.CheckedChanged += Layer_CheckedChanged;
                    layerToolStripMenuItem.DropDownItems.Add(item);
                }

                Layer_CheckedChanged(null, null);
            }
        }

        void Layer_CheckedChanged(object? sender, EventArgs e)
        {
            isoMap.ActiveLayers.Clear();
            foreach (ToolStripMenuItem item in layerToolStripMenuItem.DropDownItems)
            {
                if (item.Checked)
                {
                    isoMap.ActiveLayers.Add((int)item.Tag);
                }
            }
            isoMap.ReRender();
        }
    }
}
