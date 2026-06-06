using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace lab25
{
    public partial class Form1 : Form
    {
        string dbPath;
        SQLiteConnection connection;

        public Form1()
        {
            InitializeComponent();
            string dbPath = System.IO.Path.Combine(Application.StartupPath, "kindergarten.db");
            connection = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;");
            CreateDatabase();
            LoadGroups();
            LoadChildren();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void CreateDatabase()
        {
            connection.Open();

            string createGroups = @"CREATE TABLE IF NOT EXISTS groups (
                group_id INTEGER PRIMARY KEY AUTOINCREMENT,
                group_name TEXT NOT NULL,
                teacher TEXT NOT NULL,
                room INTEGER
            )";

            string createChildren = @"CREATE TABLE IF NOT EXISTS children (
                child_id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                age INTEGER,
                parent_name TEXT,
                phone TEXT,
                group_id INTEGER,
                FOREIGN KEY(group_id) REFERENCES groups(group_id)
            )";

            new SQLiteCommand(createGroups, connection).ExecuteNonQuery();
            new SQLiteCommand(createChildren, connection).ExecuteNonQuery();

            long count = (long)new SQLiteCommand("SELECT COUNT(*) FROM groups", connection).ExecuteScalar();

            if (count == 0)
            {
                string insertGroups = @"
                    INSERT INTO groups (group_name, teacher, room) VALUES ('Сонечко', 'Іваненко О.М.', 1);
                    INSERT INTO groups (group_name, teacher, room) VALUES ('Зірочка', 'Петренко В.І.', 2);
                    INSERT INTO groups (group_name, teacher, room) VALUES ('Веселка', 'Коваль Н.П.', 3);
                ";
                new SQLiteCommand(insertGroups, connection).ExecuteNonQuery();

                string insertChildren = @"
                    INSERT INTO children (name, age, parent_name, phone, group_id) VALUES ('Петренко Іван', 5, 'Петренко О.В.', '050-111-22-33', 1);
                    INSERT INTO children (name, age, parent_name, phone, group_id) VALUES ('Коваль Марія', 4, 'Коваль П.І.', '067-222-33-44', 1);
                    INSERT INTO children (name, age, parent_name, phone, group_id) VALUES ('Іванов Олег', 6, 'Іванов С.М.', '073-333-44-55', 2);
                    INSERT INTO children (name, age, parent_name, phone, group_id) VALUES ('Мельник Анна', 3, 'Мельник Т.О.', '063-444-55-66', 2);
                    INSERT INTO children (name, age, parent_name, phone, group_id) VALUES ('Бойко Дмитро', 5, 'Бойко В.А.', '050-555-66-77', 3);
                ";
                new SQLiteCommand(insertChildren, connection).ExecuteNonQuery();
            }

            connection.Close();
        }

        //ЗАВАНТАЖЕННЯ

        private void LoadGroups()
        {
            connection.Open();
            SQLiteDataAdapter adapter = new SQLiteDataAdapter("SELECT * FROM groups", connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            connection.Close();

            dgvGroups.DataSource = dt;
            if (dgvGroups.Columns["group_id"] != null)
                dgvGroups.Columns["group_id"].Visible = false;
            dgvGroups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            DataTable dtCombo = dt.Copy();
            cmbGroup.DataSource = dtCombo;
            cmbGroup.DisplayMember = "group_name";
            cmbGroup.ValueMember = "group_id";
        }

        private void LoadChildren()
        {
            connection.Open();
            string query = @"SELECT c.child_id, c.name AS 'name', c.age AS 'age', 
                            c.parent_name AS 'parent_name', c.phone AS 'phone', 
                            g.group_name AS 'group_name'
                            FROM children c
                            LEFT JOIN groups g ON c.group_id = g.group_id";
            SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            connection.Close();

            dgvChildren.DataSource = dt;
            if (dgvChildren.Columns["child_id"] != null)
                dgvChildren.Columns["child_id"].Visible = false;
            dgvChildren.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        //ДІТИ

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtAge.Text == "")
            {
                MessageBox.Show("Заповніть ім'я та вік!");
                return;
            }

            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Вік має бути числом!");
                return;
            }

            connection.Open();
            string query = @"INSERT INTO children (name, age, parent_name, phone, group_id)
                            VALUES (@name, @age, @parent, @phone, @group)";
            SQLiteCommand cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@parent", txtParent.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@group", cmbGroup.SelectedValue);
            cmd.ExecuteNonQuery();
            connection.Close();

            LoadChildren();
            ClearChildFields();
            MessageBox.Show("Дитину додано!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvChildren.CurrentRow == null)
            {
                MessageBox.Show("Оберіть запис у таблиці!");
                return;
            }

            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Вік має бути числом!");
                return;
            }

            int id = (int)(long)dgvChildren.CurrentRow.Cells["child_id"].Value;

            connection.Open();
            string query = @"UPDATE children SET name=@name, age=@age,
                            parent_name=@parent, phone=@phone, group_id=@group
                            WHERE child_id=@id";
            SQLiteCommand cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@parent", txtParent.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@group", cmbGroup.SelectedValue);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            connection.Close();

            LoadChildren();
            ClearChildFields();
            MessageBox.Show("Запис оновлено!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvChildren.CurrentRow == null)
            {
                MessageBox.Show("Оберіть запис у таблиці!");
                return;
            }

            if (MessageBox.Show("Видалити запис?", "Підтвердження",
                MessageBoxButtons.YesNo) == DialogResult.No) return;

            int id = (int)(long)dgvChildren.CurrentRow.Cells["child_id"].Value;

            connection.Open();
            SQLiteCommand cmd = new SQLiteCommand("DELETE FROM children WHERE child_id=@id", connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            connection.Close();

            LoadChildren();
            MessageBox.Show("Запис видалено!");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            connection.Open();
            string query = @"SELECT c.child_id, c.name, c.age, c.parent_name,
                            c.phone, g.group_name
                            FROM children c
                            LEFT JOIN groups g ON c.group_id = g.group_id
                            WHERE c.name LIKE @search OR c.parent_name LIKE @search";
            SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
            adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            connection.Close();

            dgvChildren.DataSource = dt;
            if (dgvChildren.Columns["child_id"] != null)
                dgvChildren.Columns["child_id"].Visible = false;

            if (dt.Rows.Count == 0)
                MessageBox.Show("Нічого не знайдено!");
        }

        private void dgvChildren_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvChildren.Rows[e.RowIndex];
            txtName.Text = row.Cells["name"].Value?.ToString();
            txtAge.Text = row.Cells["age"].Value?.ToString();
            txtParent.Text = row.Cells["parent_name"].Value?.ToString();
            txtPhone.Text = row.Cells["phone"].Value?.ToString();
        }

        private void ClearChildFields()
        {
            txtName.Text = "";
            txtAge.Text = "";
            txtParent.Text = "";
            txtPhone.Text = "";
        }

        //ГРУПИ

        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            if (txtGroupName.Text == "" || txtTeacher.Text == "")
            {
                MessageBox.Show("Заповніть назву групи та вихователя!");
                return;
            }

            int room = 0;
            int.TryParse(txtRoom.Text, out room);

            connection.Open();
            string query = "INSERT INTO groups (group_name, teacher, room) VALUES (@name, @teacher, @room)";
            SQLiteCommand cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@name", txtGroupName.Text);
            cmd.Parameters.AddWithValue("@teacher", txtTeacher.Text);
            cmd.Parameters.AddWithValue("@room", room);
            cmd.ExecuteNonQuery();
            connection.Close();

            LoadGroups();
            txtGroupName.Text = "";
            txtTeacher.Text = "";
            txtRoom.Text = "";
            MessageBox.Show("Групу додано!");
        }

        private void btnDeleteGroup_Click(object sender, EventArgs e)
        {
            if (dgvGroups.CurrentRow == null)
            {
                MessageBox.Show("Оберіть групу!");
                return;
            }

            if (MessageBox.Show("Видалити групу?", "Підтвердження",
                MessageBoxButtons.YesNo) == DialogResult.No) return;

            int id = (int)(long)dgvGroups.CurrentRow.Cells["group_id"].Value;

            connection.Open();
            SQLiteCommand cmd = new SQLiteCommand("DELETE FROM groups WHERE group_id=@id", connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            connection.Close();

            LoadGroups();
            MessageBox.Show("Групу видалено!");
        }

        private void dgvGroups_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvGroups.Rows[e.RowIndex];
            txtGroupName.Text = row.Cells["group_name"].Value?.ToString();
            txtTeacher.Text = row.Cells["teacher"].Value?.ToString();
            txtRoom.Text = row.Cells["room"].Value?.ToString();
        }

        //ЗВІТИ

        private void btnReport1_Click(object sender, EventArgs e)
        {
            connection.Open();
            string query = @"SELECT g.group_name AS 'Група',
                            g.teacher AS 'Вихователь',
                            g.room AS 'Кімната',
                            COUNT(c.child_id) AS 'Кількість дітей'
                            FROM groups g
                            LEFT JOIN children c ON g.group_id = c.group_id
                            GROUP BY g.group_id";
            SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            connection.Close();

            dgvReport.DataSource = dt;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            connection.Open();
            string query = @"SELECT age AS 'Вік',
                            COUNT(*) AS 'Кількість дітей'
                            FROM children
                            GROUP BY age
                            ORDER BY age";
            SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            connection.Close();

            dgvReport.DataSource = dt;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        //ЗАКРИТТЯ

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (connection != null && connection.State == ConnectionState.Open)
                connection.Close();
        }
    }
}