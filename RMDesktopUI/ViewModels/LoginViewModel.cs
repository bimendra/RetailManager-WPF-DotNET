using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Caliburn.Micro;
using RMDesktopUI.Helpers;

namespace RMDesktopUI.ViewModels
{
  public class LoginViewModel: Screen
  {
    private string _userName;
    private string _password;
    private readonly IAPIHelper _apiHelper;

    public LoginViewModel(IAPIHelper apiHelper)
    {
      _apiHelper = apiHelper;
    }

    public string UserName
    {
      get => _userName;
      set
      {
        _userName = value;
        NotifyOfPropertyChange(() => UserName);
        NotifyOfPropertyChange(() => CanLogIn);
      }
    }

    public string Password
    {
      get => _password;
      set
      {
        _password = value;
        NotifyOfPropertyChange(() => Password);
        NotifyOfPropertyChange(() => CanLogIn);
      }
    }

    public bool CanLogIn => !string.IsNullOrWhiteSpace(UserName)
                     && !string.IsNullOrWhiteSpace(Password);

    public async Task LogIn(string userName, string password)
    {
      try
      {
        var result = await _apiHelper.Authenticate(UserName, Password);
      }
      catch (Exception e)
      {
        Console.WriteLine(e.Message);
      }
    }
  }
}
