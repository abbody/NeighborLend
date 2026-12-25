# NeighborLend

A mobile app that lets neighbors share tools: list what you own, borrow what you need, and agree on the details in chat.

Built with .NET MAUI and C# as a class project. Android is the target platform.

## Features

- Register and log in with email and password
- Add, edit and delete your tools, with a photo from the gallery or camera
- Browse tools and filter them by category
- Borrow a tool that is available
- Chat with a tool's owner
- Profile page listing your own tools

## Tech stack

| Part | Used |
|---|---|
| Framework | .NET MAUI (.NET 10) |
| Languages | C#, XAML |
| Database | Firebase Realtime Database, through its REST API (no SDK) |
| Device features | `MediaPicker` (camera and gallery), `Preferences` |

## How it works

```
Views (XAML + code-behind)
  -> DataService      app state and logic (singleton)
  -> FirebaseHelper   HTTP requests
  -> Firebase Realtime Database
```

Data is stored under `NeighborLend/` in five tables: `Users`, `Tools`, `ChatRooms`, `ChatMessages` and `BorrowRecords`.

Tool photos are resized and saved inside the tool record as base64 JPEG, so every device can display them.

## Project structure

```
NeighborLend/
  Models/     data classes
  Services/   DataService, FirebaseHelper, image and name helpers
  Views/      app screens
  Platforms/  platform-specific files
  Resources/  styles, images, fonts
```

## Getting started

You need the .NET 10 SDK with the MAUI workload, and an Android emulator or phone (Android 5.0 or later).

1. Clone the repository:

   ```bash
   git clone https://github.com/abbody/NeighborLend.git
   ```

2. To use your own database, create a Firebase Realtime Database and change `BaseUrl` in `NeighborLend/Services/FirebaseHelper.cs`.

3. Open `NeighborLend.sln` in Visual Studio, choose an Android device and run. Or from the command line:

   ```bash
   dotnet build NeighborLend/NeighborLend.csproj -f net10.0-android -t:Run
   ```

## Known limitations

This is a learning project and is **not safe for real user data**.

- The database rules allow anyone to read and write.
- Passwords are stored in plain text and checked on the device. Do not register with a password you use elsewhere.
- Chat does not update live. Reopen a conversation to see new messages.
- All records are downloaded and filtered on the device, which will not scale.
