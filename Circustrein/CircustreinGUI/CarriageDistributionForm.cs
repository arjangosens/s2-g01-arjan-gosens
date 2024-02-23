using CircustreinDomain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CircustreinGUI
{
    public partial class CarriageDistributionForm : Form
    {
        private List<Carriage> _carriages;
        public CarriageDistributionForm(List<Carriage> carriages)
        {
            _carriages = carriages;
            InitializeComponent();
            AddCarriages();
        }

        private void AddCarriages()
        {
            foreach (Carriage carriage in _carriages)
            {
                Panel carriagePanel = new Panel()
                {
                    Width = 200,
                    Height = 120,
                    Margin = new Padding(10)
                };

                Label lblCarriageInfo = new Label()
                {
                    Text = $"Capacity left: {carriage.CapacityLeft}/{carriage.Capacity}",
                    Width = 200,
                    Height = 20,
                    Location = new Point(0, 0)
                };


                ListBox lbxAnimals = new ListBox()
                {
                    Width = 200,
                    Height = 100,
                    Location = new Point(0, 20)
                };

                if (carriage.Carnivore != null)
                {
                    lbxAnimals.Items.Add(carriage.Carnivore);
                }

                foreach (Animal herbivore in carriage.Herbivores)
                {
                    lbxAnimals.Items.Add(herbivore);
                }

                carriagePanel.Controls.Add(lblCarriageInfo);
                carriagePanel.Controls.Add(lbxAnimals);

                flowLayoutPanelCarriages.Controls.Add(carriagePanel);
            }
        }
    }
}
