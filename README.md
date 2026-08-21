# 🧾 Invoice Management

A Windows desktop application built with **WPF and .NET 8** featuring a password-protected login screen and a clean view-navigation pattern. Uses a `ContentControl`-based architecture to swap views without opening new windows — the foundation of the MVVM pattern used in production WPF apps.

## ✨ Features

### Login Screen

- Password entry with a disabled Login button until input is detected
- Authenticates against a **Windows environment variable** — no hardcoded passwords in source code
- Clear error messages for wrong password or missing configuration
- Password field is cleared after every attempt for security

### Invoice List (post-login)

- Displays a formatted list of people and their salaries
- **Logout button** returns cleanly to the login screen

---

## 🛠️ Tech Stack

| Technology                            | Purpose                 |
| ------------------------------------- | ----------------------- |
| C# / .NET 8                           | Language and runtime    |
| WPF (Windows Presentation Foundation) | Desktop UI framework    |
| XAML                                  | UI layout and styling   |
| `UserControl` + `ContentControl`      | View navigation pattern |
| Windows Environment Variables         | Secure password storage |

---

## ⚙️ Setup — Environment Variable

The app reads the password from a Windows environment variable named `InvoiceManagement`. You must set this before running.

### Option A — Windows Settings (permanent)

1. Open **Start** → search **"Edit the system environment variables"**
2. Click **Environment Variables...**
3. Under **User variables**, click **New**
4. Set **Variable name**: `InvoiceManagement`
5. Set **Variable value**: your chosen password
6. Click OK and **restart the app**

### Option B — PowerShell (current session only)

```powershell
$env:InvoiceManagement = "your_password_here"
```

### Option C — Command Prompt (current session only)

```cmd
set InvoiceManagement=your_password_here
```

> ⚠️ If you set the variable via Windows Settings, restart the app for the change to take effect.

---

## 🚀 Getting Started

### Prerequisites

- Windows 10 or later
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload

### Steps

1. Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/InvoiceManagement.git
```

2. Set the environment variable (see above)

3. Open `InvoiceManagement.sln` in Visual Studio and press **F5**, or run:

```bash
dotnet run --project InvoiceManagement
```

---

## 🏗️ Architecture

The app uses a **ContentControl navigation pattern** — `MainWindow` is a shell that hosts swappable `UserControl` views:

```
MainWindow
  └── MainContent (ContentControl)
        └── LoginView              ← loaded on startup
              └── LoginContent (ContentControl)
                    └── InvoiceList  ← swapped in after successful login
```

This is the foundation of the **MVVM pattern** used in production WPF applications, where views are swapped based on a ViewModel rather than opening new windows.

---

## 📁 Project Structure

```
InvoiceManagement/
├── Data/
│   └── Person.cs               # Person model (PersonName, Salary)
├── App.xaml                    # Application entry point
├── App.xaml.cs
├── MainWindow.xaml             # Shell window with ContentControl
├── MainWindow.xaml.cs
├── LoginView.xaml              # Login UI
├── LoginView.xaml.cs           # Login logic and logout handler
├── InvoiceList.xaml            # Invoice list UI with logout button
├── InvoiceList.xaml.cs         # List logic and logout event
├── AssemblyInfo.cs             # WPF theme metadata
└── InvoiceManagement.csproj
```

---

## 🔧 Potential Improvements

- [ ] Load invoice data from a database or JSON file
- [ ] Implement full **MVVM** with `INotifyPropertyChanged` and `ICommand`
- [ ] Add **Create / Edit / Delete** operations for invoices
- [ ] Add a username field alongside the password
- [ ] Hash the stored password instead of using plaintext

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
