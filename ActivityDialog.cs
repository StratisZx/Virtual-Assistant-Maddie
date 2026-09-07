using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mady
{
    public partial class ActivityDialog : Form
    {
        public enum ActivityAction
        {
            Add,
            Delete,
            Cancel
        }

        public ActivityAction SelectedAction { get; private set; }

        public ActivityDialog(string activitiesText)
        {
            InitializeComponent();
            labelActivities.Text = activitiesText;
            SelectedAction = ActivityAction.Cancel; 
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            SelectedAction = ActivityAction.Add;
            this.Close();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            SelectedAction = ActivityAction.Delete;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            SelectedAction = ActivityAction.Cancel;
            this.Close();
        }
    }
}
