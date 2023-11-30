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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF.VetApp.Controls
{
    /// <summary>
    /// Interaction logic for BindablePasswordBoxUserAccount.xaml
    /// </summary>
    public partial class BindablePasswordBoxUserAccount : UserControl
    {
        //public static readonly DependencyProperty PasswordProperty =
        //        DependencyProperty.Register("Password", typeof(string), typeof(BindablePasswordBoxUserAccount));
        private bool _isPasswordChanging;
        public string Password
        {
            get { return (string)GetValue(PasswordProperty); }
            set { SetValue(PasswordProperty, value); }
        }

        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register("Password", typeof(string), typeof(BindablePasswordBoxUserAccount),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    PasswordPropertyChanged, null, false, UpdateSourceTrigger.PropertyChanged));
        private static void PasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is BindablePasswordBoxUserAccount passwordBox)
            {
                passwordBox.UpdatePassword();
            }
        }

        public BindablePasswordBoxUserAccount()
        {
            InitializeComponent();
        }
        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _isPasswordChanging = true;
            Password = txtPassword.Password;
            _isPasswordChanging = false;
        }
        private void UpdatePassword()
        {
            if (!_isPasswordChanging)
            {
                txtPassword.Password = Password;
            }
        }
    }
}
