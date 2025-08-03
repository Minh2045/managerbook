using Bookmanagement.DAL.Models;
using Bookmanagement.DAL.Repository;
using BookManagement.BAL.Service;
using System.Windows;

namespace BookmanagementWPF
{
    public partial class AddEditUserWindow : Window
    {
        private readonly UserService _userService;
        private readonly RoleService _roleService;
        private readonly bool _isEditMode;
        private readonly User? _editingUser;

        public AddEditUserWindow(bool isEditMode, User? userToEdit = null)
        {
            InitializeComponent();

            _userService = new UserService(new UserRepository(new BansachContext()));
            _roleService = new RoleService(new RoleRepository(new BansachContext()));
            _isEditMode = isEditMode;
            _editingUser = userToEdit;

            LoadRoles();

            if (_isEditMode && _editingUser != null)
            {
                this.Title = "Edit User";
                txtFullName.Text = _editingUser.FullName;
                txtEmail.Text = _editingUser.Email;
                txtUsername.Text = _editingUser.Username;
                txtPassword.Password = _editingUser.Password;
                cbRole.SelectedValue = _editingUser.RoleId;
            }
        }

        private void LoadRoles()
        {
            cbRole.ItemsSource = _roleService.GetAllRoles();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var newUser = new User
            {
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Password,
                RoleId = (int)cbRole.SelectedValue,
                Status = "active"
            };

            _userService.AddUser(newUser);
            MessageBox.Show("User added successfully!");
            this.Close();
        }
    }
}