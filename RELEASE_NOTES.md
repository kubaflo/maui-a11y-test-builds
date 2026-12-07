Test build of the .NET MAUI template sample app (`dotnet new maui --sample-content`). It includes the accessibility fixes from https://github.com/dotnet/maui/pull/41383 (base `candidate/11.0.1xx-sr3`, head `874c27893bbfe25ac73fa5d173eb84f3e3e61aea`): the Task Categories text list, a checkmark on selected tags, and label/heading association for Tags and Categories.

Built in GitHub Actions with the .NET 11 SDK, the .NET 11 MAUI workload and Syncfusion.Maui.Toolkit 1.0.11. Not an official Microsoft release.

**Windows x64**: download `MAUI-Template-Sample-Windows-x64.zip`, extract it, and run `A11yApp.exe`. It is self-contained and unpackaged, so no installer, certificate or SDK is needed. Windows SmartScreen may warn because the app is unsigned.

**Android**: install `MAUI-Template-Sample-Android.apk` (signed with a debug key; allow installing from unknown sources).

Verify downloads against `SHA256SUMS.txt`.
