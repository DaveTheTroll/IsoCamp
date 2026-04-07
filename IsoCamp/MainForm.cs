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

        void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this)== DialogResult.OK)
            {
                string contents = File.ReadAllText(openFileDialog.FileName);
                Camp? camp = JsonSerializer.Deserialize<Camp>(contents);
                propertyGrid.SelectedObject = camp;
            }
        }
    }
}
