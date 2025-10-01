## Sk Pay - WinUI 3 (Kiosk) on .NET 8

### Build
- Install .NET 8 SDK and Windows App SDK tooling
- Build projects:
```bash
dotnet build ./src/SkPay.Core/SkPay.Core.csproj -c Release
dotnet build ./src/SkPay.App/SkPay.App.csproj -c Release
```

### MVVM & DI
- Uses CommunityToolkit.Mvvm for `ObservableObject` and `[RelayCommand]`
- DI via `Microsoft.Extensions.Hosting` configured in `App.xaml.cs`

### Encrypted Logs
- AES (CBC, PKCS7) with per-message IV
- DPAPI LocalMachine protects the AES key
- Logs sent asynchronously via HTTP to a central endpoint

### Kiosk Mode (Windows 11)
- Use Assigned Access (single-app kiosk) to lock session to this app
- Steps:
  - Settings → Accounts → Other users → Set up a kiosk → Choose app (packaged deployment required)
  - Or PowerShell:
```powershell
Set-AssignedAccess -UserName KioskUser -AppName "YourAppAUMID"
```
- For unpackaged dev builds, test fullscreen only; Assigned Access requires packaged MSIX

### Maintenance Console Security
- Requires Windows Hello verification plus a technician PIN
- PIN stored under `%ProgramData%/SkPay/pin.dat`, DPAPI-protected, salted PBKDF2-SHA256

### Notes
- To use Windows Hello APIs, app targets `net8.0-windows10.0.19041.0`
- For production, replace `logs.example.com` with your ingestion endpoint and pin provisioning UI

# php-getting-started

A barebones PHP app that makes use of the [Silex](http://silex.sensiolabs.org/) web framework, which can easily be deployed to Heroku.

This application supports the [Getting Started with PHP on Heroku](https://devcenter.heroku.com/articles/getting-started-with-php) article - check it out.

## Deploying

Install the [Heroku Toolbelt](https://toolbelt.heroku.com/).

```sh
$ git clone git@github.com:heroku/php-getting-started.git # or clone your own fork
$ cd php-getting-started
$ heroku create
$ git push heroku master
$ heroku open
```

or

[![Deploy to Heroku](https://www.herokucdn.com/deploy/button.png)](https://heroku.com/deploy)

## Documentation

For more information about using PHP on Heroku, see these Dev Center articles:

- [Getting Started with PHP on Heroku](https://devcenter.heroku.com/articles/getting-started-with-php)
- [PHP on Heroku](https://devcenter.heroku.com/categories/php)
