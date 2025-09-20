# 🔐 Password Manager

A cross-platform and full-stack Password Manager app built to run smooth, local, and 🔥 offline — no cloud, no BS.

## 💡 What’s Inside?

This is a multi-platform beast:

| Layer         | Tech                             |
|---------------|----------------------------------|
| 🧠 API        | ASP.NET Core 8 + SQLite           |
| 📱 Frontend   | Flutter (mobile + desktop)        |
| 🖥️ Frontend   | WinForms (.NET 8)                 |
| 📡 Hosting    | Local network-based API access    |
  
## ⚙️ Tech Stack

- **Backend**: ASP.NET Core Web API (.NET 8)
- **Database**: SQLite (file-based, lightweight, zero config)
- **Frontend #1**: Flutter (cross-platform UI)
- **Frontend #2**: WinForms (.NET 8 desktop UI)
- **API Access**: Via your local network IP — fully self-hosted!

## ✨ Features

- 🔐 User authentication (with default credential detection)
- 🧾 Manage password entries: title, username, password, notes, etc.
- ✍️ Edit username + password (and forced update on first login!)
- 🖥️ WinForms app for Windows
- 📱 Flutter app (Android, iOS, Web, Desktop)
- 🌐 API hosted on your **local network**
- 💾 SQLite for offline data storage

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/Wnanovex/PasswordManager.git
cd PasswordManager
```

### 2. Run the ASP.NET Core API

```bash
cd PasswordManager.API
dotnet run
```

- Make sure you have .NET 8 SDK
- The API will listen on `http://0.0.0.0:5000` (your IP if exposing on local network).
- SQLite DB (`PasswordManager.db`) will be generated automatically.

### 3. Run the Flutter App

```bash
cd password_manager_app
flutter pub get
flutter run
```

- You can target Android, iOS, Web, or Desktop.
- Update the API base URL in `/lib/utils/api_config.dart` to match your local IP.

### 4. Run the WinForms App

```bash
cd PasswordManager.WinForms
dotnet run
```

- Make sure the API is running before launching.
- The app consumes the same REST API.

## 🔧 API Notes

- Base URL: `http://<your-local-ip>:5000/api/`
- Default Credentials: `Username: user`, `Password: 123456`
- On first login, you’ll be prompted to update credentials.


## Screenshots

### Flutter UI


<div align="center">

  <img src="assets/mobile/Screenshot1.jpg" alt="Screenshot1" width="300"/>
  <img src="assets/mobile/Screenshot2.jpg" alt="Screenshot2" width="300"/>
  <img src="assets/mobile/Screenshot3.jpg" alt="Screenshot3" width="300"/>
  <img src="assets/mobile/Screenshot4.jpg" alt="Screenshot4" width="300"/>
  <img src="assets/mobile/Screenshot5.jpg" alt="Screenshot5" width="300"/>

</div>

### WinForms UI

![Screenshot6](assets/WinForms/Screenshot6.png)

![Screenshot7](assets/WinForms/Screenshot7.png)

![Screenshot8](assets/WinForms/Screenshot8.png)
