using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace prakt15_panarin
{
    public partial class Form1 : Form
    {
        private StudentGroup studentGroup;

        public Form1()
        {
            InitializeComponent();
            studentGroup = new StudentGroup();
            SetupDataGridView();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnDelete.Click += btnDelete_Click;
            студентToolStripMenuItem.Click += студентToolStripMenuItem_Click;
            поискToolStripMenuItem.Click += поискToolStripMenuItem_Click;
            сортировкаToolStripMenuItem.Click += сортировкаToolStripMenuItem_Click;
            данныеToolStripMenuItem.Click += данныеToolStripMenuItem_Click;
            UpdateStudentList();
        }

        private void SetupDataGridView()
        {
            dgvStudentList.Columns.Clear();
            dgvStudentList.Columns.Add("colSurname", "Фамилия");
            dgvStudentList.Columns.Add("colName", "Имя");
            dgvStudentList.Columns.Add("colBirth", "Дата рождения");
            dgvStudentList.Columns.Add("colPhone", "Телефон");
            dgvStudentList.Rows.Clear();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            {
                MessageBox.Show("Введите фамилию");
                txtSurname.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите имя");
                txtName.Focus();
                return;
            }
            if (maskedTextBoxPhone.Text.Contains("_") || string.IsNullOrWhiteSpace(maskedTextBoxPhone.Text))
            {
                MessageBox.Show("Введите номер телефона");
                maskedTextBoxPhone.Focus();
                return;
            }

            Student newStudent = new Student(
                txtSurname.Text.Trim(),
                txtName.Text.Trim(),
                dtpBirthday.Value,
                maskedTextBoxPhone.Text
            );

            studentGroup.AddStudent(newStudent);

            txtSurname.Clear();
            txtName.Clear();
            maskedTextBoxPhone.Clear();

            UpdateStudentList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudentList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите студента для удаления");
                return;
            }

            int index = dgvStudentList.SelectedRows[0].Index;
            studentGroup.RemoveAt(index);
            UpdateStudentList();
        }

        private void UpdateStudentList()
        {
            dgvStudentList.Rows.Clear();
            var students = studentGroup.GetAll();
            foreach (var s in students)
            {
                dgvStudentList.Rows.Add(s.Surname, s.Name, s.BirthDate.ToString("dd.MM.yyyy"), s.Phone);
            }
            lblCount.Text = $"Всего: {studentGroup.Count}";
        }

        private void студентToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var students = studentGroup.GetAll();
            if (students.Count == 0)
            {
                MessageBox.Show("Список студентов пуст");
                return;
            }
            string text = "";
            foreach (var s in students)
            {
                text += $"{s.Surname} {s.Name}, {s.BirthDate:dd.MM.yyyy}, {s.Phone}\n";
            }
            MessageBox.Show(text, "Список студентов");
        }

        private void поискToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Form();
            f.Text = "Поиск студента";
            f.Size = new System.Drawing.Size(400, 250);
            f.StartPosition = FormStartPosition.CenterParent;

            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "По фамилии", "По телефону", "По дате рождения" });
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.SelectedIndex = 0;
            cb.Location = new System.Drawing.Point(20, 20);
            cb.Size = new System.Drawing.Size(340, 23);

            TextBox tb = new TextBox();
            tb.Location = new System.Drawing.Point(20, 60);
            tb.Size = new System.Drawing.Size(340, 23);

            DateTimePicker dt = new DateTimePicker();
            dt.Location = new System.Drawing.Point(20, 60);
            dt.Size = new System.Drawing.Size(340, 23);
            dt.Visible = false;

            Button btn = new Button();
            btn.Text = "Найти";
            btn.Location = new System.Drawing.Point(20, 100);
            btn.Size = new System.Drawing.Size(100, 30);

            ListBox lb = new ListBox();
            lb.Location = new System.Drawing.Point(20, 140);
            lb.Size = new System.Drawing.Size(340, 60);

            cb.SelectedIndexChanged += (s, ev) =>
            {
                if (cb.SelectedItem.ToString() == "По дате рождения")
                {
                    tb.Visible = false;
                    dt.Visible = true;
                }
                else
                {
                    tb.Visible = true;
                    dt.Visible = false;
                }
            };

            btn.Click += (s, ev) =>
            {
                lb.Items.Clear();
                List<Student> res = new List<Student>();

                string type = cb.SelectedItem.ToString();

                if (type == "По фамилии")
                {
                    if (string.IsNullOrWhiteSpace(tb.Text))
                    {
                        MessageBox.Show("Введите фамилию");
                        return;
                    }
                    res = studentGroup.SearchBySurname(tb.Text);
                }
                else if (type == "По телефону")
                {
                    if (string.IsNullOrWhiteSpace(tb.Text))
                    {
                        MessageBox.Show("Введите телефон");
                        return;
                    }
                    res = studentGroup.SearchByPhone(tb.Text);
                }
                else
                {
                    res = studentGroup.SearchByBirthDate(dt.Value);
                }

                if (res.Count == 0)
                {
                    lb.Items.Add("Студенты не найдены");
                }
                else
                {
                    foreach (var st in res)
                    {
                        lb.Items.Add($"{st.Surname} {st.Name}, {st.BirthDate:dd.MM.yyyy}, {st.Phone}");
                    }
                }
            };

            f.Controls.Add(cb);
            f.Controls.Add(tb);
            f.Controls.Add(dt);
            f.Controls.Add(btn);
            f.Controls.Add(lb);
            f.ShowDialog();
        }

        private void сортировкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Form();
            f.Text = "Сортировка";
            f.Size = new System.Drawing.Size(300, 120);
            f.StartPosition = FormStartPosition.CenterParent;

            ComboBox cb = new ComboBox();
            cb.Items.AddRange(new string[] { "По фамилии", "По дате рождения" });
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.SelectedIndex = 0;
            cb.Location = new System.Drawing.Point(20, 20);
            cb.Size = new System.Drawing.Size(240, 23);

            Button btn = new Button();
            btn.Text = "Сортировать";
            btn.Location = new System.Drawing.Point(20, 60);
            btn.Size = new System.Drawing.Size(100, 30);

            btn.Click += (s, ev) =>
            {
                if (cb.SelectedItem.ToString() == "По фамилии")
                    studentGroup.SortBySurname();
                else
                    studentGroup.SortByBirthDate();
                UpdateStudentList();
                f.Close();
            };

            f.Controls.Add(cb);
            f.Controls.Add(btn);
            f.ShowDialog();
        }

        private void данныеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(studentGroup.GetReport(), "Отчет по группе");
        }
    }
}