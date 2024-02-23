using CircustreinAppLogic;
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
    public partial class AnimalOverviewForm : Form
    {
        private List<Animal> _animals;
        public AnimalOverviewForm()
        {
            _animals = new List<Animal>();
            InitializeComponent();
        }

        private void AnimalOverviewForm_Load(object sender, EventArgs e)
        {

        }

        private void AddAnimal(object sender, EventArgs e)
        {
            AddAnimalForm addAnimalForm = new AddAnimalForm();
            addAnimalForm.ShowDialog();
            if (addAnimalForm.DialogResult == DialogResult.OK && addAnimalForm.Animal != null)
            {
                _animals.Add(addAnimalForm.Animal);
                listBoxAnimals.Items.Add(addAnimalForm.Animal);
            }
        }

        private void DistributeAnimals(object sender, EventArgs e)
        {
            if (_animals.Count == 0)
            {
                MessageBox.Show("Please add animals first");
            }
            else
            {
                List<Carriage> carriages = CarriageDistributor.DistributeAnimals(_animals);
                CarriageDistributionForm carriageDistributionForm = new CarriageDistributionForm(carriages);
                carriageDistributionForm.ShowDialog();
            }
        }
    }
}
