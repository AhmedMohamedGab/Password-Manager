# PasswordManager

A simple, secure password manager implemented for .NET 10. Stores, retrieves and manages credentials with a focus on secure storage and minimal dependencies.

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Build & Run](#build--run)
- [Security Notes](#security-notes)
- [Contributing](#contributing)
- [License](#license)

## Overview

`PasswordManager` is a .NET 10 project that provides core password management functionality: storing entries, retrieving credentials, and secure export/import. It is intended as a starting point or example implementation and not a turnkey replacement for production-grade password managers without an external security review.

## Features

- Add, update, list, and remove credential entries.
- Secure storage using OS-native secure stores or configured encryption.
- Command-line interface and library components for integration.
- Unit tests for core functionality.

## Prerequisites

- .NET 10 SDK — download from https://dotnet.microsoft.com/
- (Optional) Platform-specific keyring tools for production storage:
  - Windows: DPAPI / Windows Credential Manager
  - macOS: Keychain
  - Linux: libsecret / Secret Service

## Build & Run

From the repository root or the project folder:

- Restore and build:
  - `dotnet build`
- Run the application:
  - `dotnet run --project PasswordManager`
- Publish (optional):
  - `dotnet publish -c Release --self-contained false -r <RID>`

Replace `<RID>` with the runtime identifier if creating platform-specific builds (e.g., `win-x64`, `osx-x64`, `linux-x64`).

## Security Notes

- Never commit secrets or master passwords to source control.
- Use strong, unique master passwords and consider integrating hardware-backed keys (TPM, Secure Enclave).
- Back up your encrypted store and verify backups can be decrypted.
- Consider a security audit before using this software to protect sensitive data.

## Contributing

Contributions are welcome. Suggested workflow:

- Fork the repository.
- Create a feature branch: `git checkout -b feat/your-feature`
- Add tests for new behavior.
- Open a pull request describing the change.

Follow existing code style and add meaningful tests for security-sensitive code.

## License

This project is provided under the MIT License.
