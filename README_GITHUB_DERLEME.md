# Bilirkişi PRO Windows build

This repository builds the Windows installer on GitHub Actions.

1. Keep this repository **Private**.
2. Push all repository files to the `main` branch.
3. Open **Actions** → **Build Bilirkişi PRO Windows Installer** → **Run workflow**.
4. Download the artifact named `BilirkisiPro_Kurulum_v3.6.10`. The artifact contains the single user-facing installer EXE and its SHA256 checksum.

The workflow invokes the project's existing `DERLE.bat` on a Windows runner. It does not publish the source ZIP as the user-facing deliverable. Test the resulting EXE on a clean Windows machine before broad distribution.
