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
    public partial class AddAnimalForm : Form
    {
        private AnimalSize _selectedSize;
        private AnimalDiet _selectedDiet;
        private Animal? _animal;

        public Animal? Animal { get => _animal; }

        public AddAnimalForm()
        {
            _selectedSize = AnimalSize.Small;
            _selectedDiet = AnimalDiet.Herbivore;
            InitializeComponent();
        }

        private void Name_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                buttonSubmit.Enabled = false;
            }
            else
            {
                buttonSubmit.Enabled = true;
            }
        }


        private void Submit_Click(object sender, EventArgs e)
        {
            _animal = new Animal(textBoxName.Text, _selectedSize, _selectedDiet);
            DialogResult = DialogResult.OK;
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void RBDiet_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;

            if (rb.Checked)
            {
                if (rb == rbDietCarnivore)
                {
                    _selectedDiet = AnimalDiet.Carnivore;
                }
                else
                {
                    _selectedDiet = AnimalDiet.Herbivore;
                }
            }
        }

        private void RBSize_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;

            if (rb.Checked)
            {
                if (rb == rbSizeSmall)
                {
                    _selectedSize = AnimalSize.Small;
                }
                else if (rb == rbSizeMedium)
                {
                    _selectedSize = AnimalSize.Medium;
                }
                else
                {
                    _selectedSize = AnimalSize.Large;
                }
            }
        }
    }
}
