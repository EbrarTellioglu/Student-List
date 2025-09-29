namespace ÖdevClass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        StudentManager studentManager = new StudentManager();
        private void Form1_Load(object sender, EventArgs e)
        {
            StudentManager studentManager = new StudentManager();
            dgrwStudents.DataSource = studentManager.GetAll();

            dgrwStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Student student = new Student();
            student.StudentId = Convert.ToInt32(tbxStudentId.Text);
            student.Id = Convert.ToInt64(tbxId.Text);
            student.FirstName = tbxFirstName.Text;
            student.LastName = tbxLastName.Text;
            student.Gender = tbxGender.Text;
            student.Class = tbxClass.Text;

            studentManager.Add(student);

            dgrwStudents.DataSource = null;
            dgrwStudents.DataSource = studentManager.GetAll();
        }

        
    }
}
