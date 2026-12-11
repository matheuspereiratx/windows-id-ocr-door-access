# Secure Door Access Control on Windows .NET ID OCR

Grant building and room access with on-premise face recognition and anti-spoofing.

Secure Door Access Control, built on the FaceOnLive SDK, for Windows (.NET ID OCR) developers who want something concrete to extend.

## About this use case

Access decisions depend on an enrolment list. Keep that list on the on-premise server and make the allow or deny call there, not in the browser or on the door panel.

## Highlights

- Turnstile and door controller integration
- 1:N identification against an enrolled staff list
- Fully on-premise, no cloud dependency
- Built on the [FaceOnLive SDK](https://github.com/FaceOnLive/ID-Card-Passport-Recognition-SDK-Windows), written in C#
- Includes a browser capture page in `frontend/` and a backend in C#

## Requirements

- .NET SDK
- Windows 10 or Windows 11
- The FaceOnLive ID Card and Passport package

## Quick start

1. Download the SDK files from [ID-Card-Passport-Recognition-SDK-Windows releases](https://github.com/FaceOnLive/ID-Card-Passport-Recognition-SDK-Windows/releases).
2. Request a license key from [FaceOnLive](https://solutions.faceonlive.si) and keep it out of source control.
3. Add the SDK following the integration guide in [ID-Card-Passport-Recognition-SDK-Windows](https://github.com/FaceOnLive/ID-Card-Passport-Recognition-SDK-Windows).
4. Start the on-premise SDK service on port 8082, activate it with your license, then start this backend and open `frontend/index.html` in a browser.

Tip: Flat surfaces and even lighting give cleaner MRZ and OCR reads.

## Project layout

```
windows-id-ocr-door-access/
├── README.md
├── .gitignore
├── Program.cs
├── Controllers/VerifyController.cs
├── Services/DocumentReader.cs
├── SecureDoorAccessControl.csproj
├── frontend/index.html
├── frontend/styles.css
└── frontend/app.js
```

## Security notes

- Never commit license keys, secrets or customer images.
- Test liveness and matching with consented test data only.

## Related FaceOnLive SDKs

- [Face Recognition SDK](https://solutions.faceonlive.si)
- [Face Liveness Detection SDK](https://solutions.faceonlive.si)
- [ID Card and Passport Recognition SDK](https://solutions.faceonlive.si)

Thanks for looking. The backend layer is intentionally small so you can swap in your own service code.
