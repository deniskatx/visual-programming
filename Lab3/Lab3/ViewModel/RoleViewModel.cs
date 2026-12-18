using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using WpfAppl.Helper;
using WpfAppl.Model;
using WpfAppl.View;

namespace WpfAppl.ViewModel
{
    public class RoleViewModel
    {
        public ObservableCollection<Role> ListRole { get; set; }
        public Role SelectedRole { get; set; }

        public RoleViewModel()
        {
            ListRole = new ObservableCollection<Role>();
            ListRole = GetRoles();
        }

        private ObservableCollection<Role> GetRoles()
        {
            using (var context = new CompanyEntities())
            {
                var query = from role in context.Roles
                            orderby role.NameRole
                            select role;
                if (query.Count() != 0)
                {
                    foreach (var c in query)
                    {
                        ListRole.Add(c);
                    }
                }
            }
            return ListRole;
        }

        #region AddRole
        private RelayCommand _addRole;
        public RelayCommand AddRole
        {
            get
            {
                return _addRole ??
                    (_addRole = new RelayCommand(obj =>
                    {
                        Role newRole = new Role();
                        WindowNewRole wnRole = new WindowNewRole
                        {
                            Title = "Новая должность",
                            DataContext = newRole
                        };
                        wnRole.ShowDialog();
                        if (wnRole.DialogResult == true)
                        {
                            using (var context = new CompanyEntities())
                            {
                                try
                                {
                                    context.Roles.Add(newRole);
                                    context.SaveChanges();
                                    ListRole.Clear();
                                    ListRole = GetRoles();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("\nОшибка добавления данных!\n" + ex.Message, "Предупреждение");
                                }
                            }
                        }
                    }, obj => true));
            }
        }
        #endregion

        #region EditRole
        private RelayCommand _editRole;
        public RelayCommand EditRole
        {
            get
            {
                return _editRole ??
                    (_editRole = new RelayCommand(obj =>
                    {
                        Role editRole = SelectedRole;
                        WindowNewRole wnRole = new WindowNewRole()
                        {
                            Title = "Редактирование должности",
                            DataContext = editRole
                        };
                        wnRole.ShowDialog();
                        if (wnRole.DialogResult == true)
                        {
                            using (var context = new CompanyEntities())
                            {
                                Role role = context.Roles.Find(editRole.Id);
                                if (role != null)
                                {
                                    if (role.NameRole != editRole.NameRole)
                                        role.NameRole = editRole.NameRole.Trim();
                                    try
                                    {
                                        context.SaveChanges();
                                        ListRole.Clear();
                                        ListRole = GetRoles();
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show("\nОшибка редактирования данных!\n" + ex.Message, "Предупреждение");
                                    }
                                }
                            }
                        }
                        else
                        {
                            ListRole.Clear();
                            ListRole = GetRoles();
                        }
                    }, obj => SelectedRole != null && ListRole.Count > 0));
            }
        }
        #endregion

        #region DeleteRole
        private RelayCommand _deleteRole;
        public RelayCommand DeleteRole
        {
            get
            {
                return _deleteRole ??
                    (_deleteRole = new RelayCommand(obj =>
                    {
                        Role role = SelectedRole;
                        using (var context = new CompanyEntities())
                        {
                            Role delRole = context.Roles.Find(role.Id);
                            if (delRole != null)
                            {
                                MessageBoxResult result = MessageBox.Show(
                                    "Удалить данные по должности: " + delRole.NameRole,
                                    "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                                if (result == MessageBoxResult.OK)
                                {
                                    try
                                    {
                                        context.Roles.Remove(delRole);
                                        context.SaveChanges();
                                        ListRole.Remove(role);
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show("\nОшибка удаления данных!\n" + ex.Message, "Предупреждение");
                                    }
                                }
                            }
                        }
                    }, obj => SelectedRole != null && ListRole.Count > 0));
            }
        }
        #endregion
    }
}
