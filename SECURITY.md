# Security Policy

## Reporting a Vulnerability

Please report security issues via **GitHub Private Vulnerability Reporting**: open the "Security" tab of this repository and use "Report a vulnerability". Do not open a public issue for security problems.

This project runs as the current user, writes only to `HKCU\Software\Classes` (via `install-menu`, removable with `uninstall-menu`), deletes files only inside `GeneratedImagesDir` (`jpg`/`jpeg`/`png` only; drive roots are rejected), and sends your wallhaven API key only to `wallhaven.cc` as the `X-Api-Key` header.
