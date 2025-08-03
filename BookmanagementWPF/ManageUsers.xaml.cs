using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Bookmanagement.DAL.Models;
using BookManagement.BAL.Service;
using Bookmanagement.DAL.Repository;

namespace BookmanagementWPF
{
    /// <summary>
    /// Interaction logic for ManageUsers.xaml
    /// </summary>
    public partial class ManageUsers : Window
    {
        private readonly User _currentUser;
        public ManageUsers(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadUsers(); 
            CheckRolePermissions();
        }
        private void LoadUsers()
        {
            var userService = new UserService(new UserRepository(new BansachContext()));
            var users = userService.GetAllUsers();
            dgUsers.ItemsSource = users;
        }
        private void CheckRolePermissions()
        {
        
            if (_currentUser.RoleId != 1)
            {
                btnAdd.IsEnabled = false;
                btnEdit.IsEnabled = false;
                btnDelete.IsEnabled = false;
                btnAdd.Opacity = 0.5;
                btnEdit.Opacity = 0.5;
                btnDelete.Opacity = 0.5;
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditUserWindow(isEditMode: false);
            addWindow.ShowDialog();

            LoadUsers(); 
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = dgUsers.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Please select a user to edit.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var editWindow = new AddEditUserWindow(isEditMode: true, userToEdit: selectedUser);
            editWindow.ShowDialog();

            LoadUsers(); // Reload lại danh sách sau khi chỉnh sửa
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                var result = MessageBox.Show($"Are you sure you want to delete {selectedUser.FullName}?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    var userService = new UserService(new UserRepository(new BansachContext()));
                    userService.DeleteUser(selectedUser.UserId);
                    MessageBox.Show("User deleted successfully.");
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show("Please select a user to delete.");
            }
        }

    }
}
