Test build of the .NET MAUI template sample app (`dotnet new maui --sample-content`). Not an official Microsoft release.

- **Template** (all platforms): includes the accessibility fixes from https://github.com/dotnet/maui/pull/41383, which is merged into `candidate/11.0.1xx-sr3`. These are the Task Categories text list, a checkmark on selected tags, and label/heading association.
- **Mac app only**: built against MAUI packages `11.0.30-ci.main.26609.129` from `net11` CI build [1718529](https://dev.azure.com/dnceng-public/public/_build/results?buildId=1718529), commit e6a5b5c2380c. The `ci.main` label is the package version CI assigned; the commit is on `net11`. These packages include the Shell flyout keyboard-navigation fixes from https://github.com/dotnet/maui/pull/41385, https://github.com/dotnet/maui/pull/41406 and https://github.com/dotnet/maui/pull/41456. The Mac app was built with Xcode 27.2 on a maintainer's Mac, because GitHub-hosted runners don't yet have Xcode 27.2. Windows and Android were built in this repository's GitHub Actions with the released .NET 11 MAUI; the Shell fix affects only iOS and Mac.

**Mac (Apple silicon and Intel)**: unzip `MAUI-Template-Sample-MacCatalyst.zip`. The app is ad-hoc signed and not notarized, so the first time, right-click the app, choose **Open**, then confirm. If macOS still blocks it, run `xattr -cr <path-to-A11yApp.app>` in Terminal.

**Windows x64**: extract `MAUI-Template-Sample-Windows-x64.zip` and run `A11yApp.exe`. It is self-contained, so no installer or certificate is needed.

**Android**: install `MAUI-Template-Sample-Android.apk` (debug-signed; allow installing from unknown sources).

Verify downloads against `SHA256SUMS.txt`.
