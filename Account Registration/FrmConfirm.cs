using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Account_Registration
{
    public partial class FrmConfirm : Form
    {
        private StudentInfoClass.DelegateText DelProgram;
        private StudentInfoClass.DelegateText DelLastName;
        private StudentInfoClass.DelegateText DelFirstName;
        private StudentInfoClass.DelegateText DelMiddleName;
        private StudentInfoClass.DelegateText DelAddress;

        private StudentInfoClass.DelegateNumber DelNumAge;
        private StudentInfoClass.DelegateNumber DelNumContactNo;
        private StudentInfoClass.DelegateNumber DelStudNo;

        public FrmConfirm()
        {
            InitializeComponent();

            DelProgram = txt => StudentInfoClass.GetProgram();
            DelLastName = txt => StudentInfoClass.GetLastName();
            DelFirstName = txt => StudentInfoClass.GetFirstName();
            DelMiddleName = txt => StudentInfoClass.GetMiddleName();
            DelAddress = txt => StudentInfoClass.GetAddress();

            DelNumAge = number => StudentInfoClass.GetAge();
            DelNumContactNo = number => StudentInfoClass.GetContactNo();
            DelStudNo = number => StudentInfoClass.GetStudentNo();
        }

        private void FrmConfirm_Load(object sender, EventArgs e)
        {
            lblStudentNoResult.Text = DelStudNo(StudentInfoClass.StudentNo).ToString();
            lblProgramResult.Text = DelProgram(StudentInfoClass.Program);
            lblLastNameResult.Text = DelLastName(StudentInfoClass.LastName);
            lblFirstNameResult.Text = DelFirstName(StudentInfoClass.FirstName);
            lblMiddleNameResult.Text = DelMiddleName(StudentInfoClass.MiddleName);
            lblAgeResult.Text = DelNumAge(StudentInfoClass.Age).ToString();
            lblContactNoResult.Text = DelNumContactNo(StudentInfoClass.ContactNo).ToString();
            lblAddressResult.Text = DelAddress(StudentInfoClass.Address);
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FrmConfirm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
