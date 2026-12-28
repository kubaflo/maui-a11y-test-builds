Test build of the .NET MAUI template sample app (`dotnet new maui --sample-content`). Not an official Microsoft release.

- **Template** (all platforms): includes the accessibility fixes from https://github.com/dotnet/maui/pull/41383 (Task Categories text list, a checkmark on selected tags, label/heading association) and https://github.com/dotnet/maui/pull/42648 (a checkmark on the current page in the flyout menu).
- **Mac and iOS simulator apps**: built against MAUI packages `11.0.30-ci.inflight.26628.21` from CI build [1748892](https://dev.azure.com/dnceng-public/public/_build/results?buildId=1748892), commit 103d0ee8561 on `net11`. These packages include the Shell flyout keyboard-navigation fixes from https://github.com/dotnet/maui/pull/41385, https://github.com/dotnet/maui/pull/41406 and https://github.com/dotnet/maui/pull/41456. Both apps were built with Xcode 27.2 on a maintainer's Mac.
- **Windows and Android apps**: built in this repository's GitHub Actions with the released .NET 11 MAUI. The Shell keyboard fix affects only iOS and Mac.

The builds were compiled but not run before publishing.

**Mac (Apple silicon and Intel)**: unzip `MAUI-Template-Sample-MacCatalyst.zip`. The app is ad-hoc signed and not notarized, so the first time, right-click the app, choose **Open**, then confirm. If macOS still blocks it, run `xattr -cr <path-to-A11yApp.app>` in Terminal.

**Windows x64**: extract `MAUI-Template-Sample-Windows-x64.zip` and run `A11yApp.exe`. It is self-contained, so no installer or certificate is needed.

**Android**: install `MAUI-Template-Sample-Android.apk` (debug-signed; allow installing from unknown sources).

**iOS simulator (needs a Mac with Xcode; does not install on a physical iPhone)**: unzip `MAUI-Template-Sample-iOS-Simulator.zip`, start an iOS 15 or later simulator, then run:

```
xcrun simctl install booted <path-to-A11yApp.app>
xcrun simctl launch booted com.companyname.a11yapp
```

Verify downloads against `SHA256SUMS.txt`.
