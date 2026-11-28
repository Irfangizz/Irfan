using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentManagementSystem;

public class MainForm : Form
{
    private readonly TextBox txtId = new();
    private readonly TextBox txtName = new();
    private readonly TextBox txtAge = new();
    private readonly TextBox txtDepartment = new();
    private readonly DataGridView grid = new();

    public MainForm()
    {
        Text = "Student Management System - CRUD";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(900, 620);
        MinimumSize = new Size(820, 560);
        BuildLayout();
        Load += (_, _) => LoadStudents();
    }

    private void BuildLayout()
    {
        var title = new Label
        {
            Text = "STUDENT MANAGEMENT SYSTEM",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top, Height = 58
        };
        Controls.Add(title);

        var entryPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top, Height = 170, Padding = new Padding(25, 10, 25, 5),
            ColumnCount = 4, RowCount = 2
        };
        entryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        entryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        entryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        entryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        entryPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        entryPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        AddEntry(entryPanel, "Student ID", txtId, 0, 0);
        AddEntry(entryPanel, "Student Name", txtName, 2, 0);
        AddEntry(entryPanel, "Age", txtAge, 0, 1);
        AddEntry(entryPanel, "Department", txtDepartment, 2, 1);
        txtId.ReadOnly = true;
        Controls.Add(entryPanel);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, Height = 58, FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(25, 5, 10, 5)
        };
        buttons.Controls.Add(MakeButton("INSERT", (_, _) => InsertStudent()));
        buttons.Controls.Add(MakeButton("UPDATE", (_, _) => UpdateStudent()));
        buttons.Controls.Add(MakeButton("DELETE", (_, _) => DeleteStudent()));
        buttons.Controls.Add(MakeButton("CLEAR", (_, _) => ClearFields()));
        buttons.Controls.Add(MakeButton("REFRESH", (_, _) => LoadStudents()));
        Controls.Add(buttons);

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionChanged += (_, _) => CopySelectedRow();
        Controls.Add(grid);
    }

    private static void AddEntry(TableLayoutPanel panel, string label, TextBox box, int col, int row)
    {
        panel.Controls.Add(new Label
        {
            Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        }, col, row);
        box.Dock = DockStyle.Fill;
        box.Margin = new Padding(3, 10, 15, 10);
        panel.Controls.Add(box, col + 1, row);
    }

    private static Button MakeButton(string text, EventHandler handler)
    {
        var button = new Button
        {
            Text = text, Width = 115, Height = 38, Margin = new Padding(5),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        button.Click += handler;
        return button;
    }

    private void LoadStudents()
    {
        try
        {
            using var con = Db.GetConnection();
            using var da = new SqlDataAdapter(
                "SELECT Id, Name, Age, Department FROM Students ORDER BY Id DESC", con);
            var table = new DataTable();
            da.Fill(table);
            grid.DataSource = table;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void InsertStudent()
    {
        if (!ValidateInputs()) return;
        try
        {
            using var con = Db.GetConnection();
            using var cmd = new SqlCommand(
                "INSERT INTO Students (Name, Age, Department) VALUES (@Name, @Age, @Department)", con);
            AddStudentParameters(cmd);
            con.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Student inserted successfully.");
            ClearFields();
            LoadStudents();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void UpdateStudent()
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("Select a student from the grid first.");
            return;
        }
        if (!ValidateInputs()) return;
        try
        {
            using var con = Db.GetConnection();
            using var cmd = new SqlCommand(
                "UPDATE Students SET Name=@Name, Age=@Age, Department=@Department WHERE Id=@Id", con);
            AddStudentParameters(cmd);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            con.Open();
            int rows = cmd.ExecuteNonQuery();
            MessageBox.Show(rows > 0 ? "Student updated successfully." : "Student ID not found.");
            LoadStudents();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    // The DELETE operation uses the SQL Server stored procedure DeleteStudent.
    private void DeleteStudent()
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("Select a student from the grid first.");
            return;
        }
        if (MessageBox.Show("Delete the selected student?", "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try
        {
            using var con = Db.GetConnection();
            using var cmd = new SqlCommand("DeleteStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            con.Open();
            int rows = cmd.ExecuteNonQuery();
            MessageBox.Show(rows > 0 ? "Student deleted successfully." : "Student ID not found.");
            ClearFields();
            LoadStudents();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void AddStudentParameters(SqlCommand cmd)
    {
        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
        cmd.Parameters.Add("@Age", SqlDbType.Int).Value = int.Parse(txtAge.Text);
        cmd.Parameters.Add("@Department", SqlDbType.NVarChar, 50).Value = txtDepartment.Text.Trim();
    }

    private bool ValidateInputs()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtAge.Text) ||
            string.IsNullOrWhiteSpace(txtDepartment.Text))
        {
            MessageBox.Show("Enter Student Name, Age and Department.");
            return false;
        }
        if (!int.TryParse(txtAge.Text, out int age) || age < 1 || age > 120)
        {
            MessageBox.Show("Enter a valid age.");
            return false;
        }
        return true;
    }

    private void CopySelectedRow()
    {
        if (grid.CurrentRow is null || grid.CurrentRow.IsNewRow) return;
        txtId.Text = Convert.ToString(grid.CurrentRow.Cells["Id"].Value) ?? "";
        txtName.Text = Convert.ToString(grid.CurrentRow.Cells["Name"].Value) ?? "";
        txtAge.Text = Convert.ToString(grid.CurrentRow.Cells["Age"].Value) ?? "";
        txtDepartment.Text = Convert.ToString(grid.CurrentRow.Cells["Department"].Value) ?? "";
    }

    private void ClearFields()
    {
        txtId.Clear();
        txtName.Clear();
        txtAge.Clear();
        txtDepartment.Clear();
        grid.ClearSelection();
    }

    private static void ShowError(Exception ex)
    {
        MessageBox.Show(ex.Message, "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
