using Infragistics.UltraChart.Shared.Styles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraChart_ColorModel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ultraChart1.ChartType = ChartType.LineChart;
            ultraChart1.DataSource = getLineData();
            ultraChart1.DataBind();

            Color[] ChartColors;
            ChartColors = new Color[] {Color.Red, Color.Violet, Color.Yellow, Color.Green, Color.Blue};
            this.ultraChart1.ColorModel.CustomPalette = ChartColors;
            this.ultraChart1.ColorModel.ModelStyle = ColorModels.CustomLinear;
        }

        private DataTable getLineData()
        {
            DataTable table = new DataTable();

            table.Columns.Add("StockName", typeof(string));
            table.Columns.Add("Monday", typeof(Int32));
            table.Columns.Add("Tuesday", typeof(Int32));
            table.Columns.Add("Wednesday", typeof(Int32));
            table.Columns.Add("Thursday", typeof(Int32));
            table.Columns.Add("Friday", typeof(Int32));

            table.Rows.Add(new object[] { "IBM", 111, 96, 85, 125, 65 });
            table.Rows.Add(new object[] { "MSN", 75, 23, 15, 75, 100 });
            table.Rows.Add(new object[] { "MCI", 55, 63, 84, 95, 80 });
            table.Rows.Add(new object[] { "ATT", 12, 12, 40, 60, 50 });
            table.Rows.Add(new object[] { "VER", 69, 95, 110, 98, 123 });

            return table;
        }
    }
}
