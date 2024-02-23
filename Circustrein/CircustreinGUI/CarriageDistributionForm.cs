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
        }
    }
}
