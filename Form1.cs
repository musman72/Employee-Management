namespace Employee_Management
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Employee employee = new Employee();
            employee.Id = Convert.ToInt32(textBox1.Text);
            employee.Name = textBox2.Text;
            employee.FatherName = textBox3.Text;
            employee.Cnic = textBox4.Text;
            employee.Designation = textBox5.Text;
            employee.Salary = Convert.ToInt32(textBox6.Text);
            employee.Department = comboBox1.Text;
            employee.HireDate = dateTimePicker1.Value;

            EmployeeContext db = new EmployeeContext();
            db.Employees.Add(employee);
            db.SaveChanges();
            MessageBox.Show("Employee Added Successfully");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Employee employee = new Employee();
            employee.Id = Convert.ToInt32(textBox1.Text);
            employee.Name = textBox2.Text;
            employee.FatherName = textBox3.Text;
            employee.Cnic = textBox4.Text;
            employee.Designation = textBox5.Text;
            employee.Salary = Convert.ToInt32(textBox6.Text);
            employee.Department = comboBox1.Text;
            employee.HireDate = dateTimePicker1.Value;

            EmployeeContext db = new EmployeeContext();
            db.Employees.Update(employee);
            db.SaveChanges();
            MessageBox.Show("Employee Updated Successfully");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Employee employee = new Employee();
            employee.Id = Convert.ToInt32(textBox1.Text);
            employee.Name = textBox2.Text;
            employee.FatherName = textBox3.Text;
            employee.Cnic = textBox4.Text;
            employee.Designation = textBox5.Text;
            employee.Salary = Convert.ToInt32(textBox6.Text);
            employee.Department = comboBox1.Text;
            employee.HireDate = dateTimePicker1.Value;

            EmployeeContext db = new EmployeeContext();
            db.Employees.Remove(employee);
            db.SaveChanges();
            MessageBox.Show("Employee Deleted Successfully");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            EmployeeContext db = new EmployeeContext();
            dataGridView1.DataSource = db.Employees.ToList();

        }
    }
}
