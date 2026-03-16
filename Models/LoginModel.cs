//using System.ComponentModel.DataAnnotations;

//namespace SalesSmartApp.Models
//{
//  public class LoginModel
//  {
//    [Required]
//    public string? UserId { get; set; }
//    [Required]
//    public string? Role { get; set; }
//    [Required]
//    public string? Username { get; set; }
//    [Required]
//    public string? Password { get; set; }
//  }
//}

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
    public class LoginModel : INotifyPropertyChanged
    {
        private string? _userId;
        private string? _role;
        private string? _username;
        private string? _password;

        [Required]
        public string? UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }

        [Required]
        public string? Role
        {
            get => _role;
            set => SetProperty(ref _role, value);
        }

        [Required]
        public string? Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        [Required]
        public string? Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}
