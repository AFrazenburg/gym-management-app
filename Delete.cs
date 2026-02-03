using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonalProject_2026_C_
{
    public partial class Delete : Form
    {
        DataHandler dh = new DataHandler();

        public Delete()
        {
            InitializeComponent();
        }

        private void idNotxt_TextChanged(object sender, EventArgs e)
        {
            dh.DeleteMem(int.Parse(idNotxt.Text));

        }
    }
}
