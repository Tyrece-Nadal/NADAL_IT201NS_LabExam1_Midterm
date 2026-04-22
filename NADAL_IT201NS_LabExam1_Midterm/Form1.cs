using System;
using System.Windows.Forms;

namespace NADAL_IT201NS_LabExam1_Midterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void PosCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var child = new POS_Cashier { MdiParent = this };
            child.Show();
        }

        private void PosAdmin4JeeInc_Click(object sender, EventArgs e)
        {
            var child = new POS_Admin { MdiParent = this };
            child.Show();
        }

        private void PosAdmin4JeeOrdering_Click(object sender, EventArgs e)
        {
            var child = new OrderingPOS_Admin { MdiParent = this };
            child.Show();
        }

        private void SimplePOS_Click(object sender, EventArgs e)
        {
            var child = new Form { MdiParent = this, Text = "Simple POS" };
            child.Show();
        }

        private void LogoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UserAccountPage_Click(object sender, EventArgs e)
        {
            var child = new User_AccountFrm { MdiParent = this };
            child.Show();
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
