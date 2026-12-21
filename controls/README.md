# Controls

Reusable presentation lives here. Windows uses WinUI 3, macOS uses AppKit, iOS and iPadOS use UIKit, and Android uses Android Views. The only playground is the Windows sample host.

- `s00pro.Mail.Controls.Core` owns platform-neutral projection and collection rules.
- `s00pro.Mail.Controls.WinUI` retains the existing reusable WinUI controls and CLR namespaces.
- `s00pro.Mail.Controls.AppKit` presents observable collections with native table rows.
- `s00pro.Presentation.Core` provides typed bindings, disposable scopes, command error handling, design tokens, and Domain-aware control rules for the Apple and Android heads, without a UI framework.
- `s00pro.Presentation.AppKit` provides Auto Layout helpers, s00proIcons, styles, surfaces, and zones for AppKit.
- `s00pro.Editor.Core` owns portable sessions, JSON contracts, operation queues, document policies, and the sole embedded reader/editor asset tree in `Editor/`.
- `s00pro.Editor.WinUI` provides WebView2 controls and Windows session adapters.
- `s00pro.Editor.WebKit` implements WKWebView sessions for macOS and iOS with generation-correlated messages and native delegate ownership.
- `s00pro.Presentation.UIKit` and `s00pro.Mail.Controls.UIKit` are the UIKit twins of the AppKit presentation and control libraries, with the same member names.
- `s00pro.Presentation.Android` and `s00pro.Mail.Controls.Android` are the Android Views twins of the UIKit libraries, with tokens in Android resources and an `ILLink.Descriptors.xml` for views that only XML layouts name.
- `s00pro.Editor.Android` implements Android `WebView` reader and editor sessions over `s00pro.Editor.Core`.
- `s00pro.Mail.Controls.Playground.WinUI` demonstrates every public Windows control. Native Mac scenarios belong in `src/s00pro.Mail.MacOS`, iOS scenarios in `src/s00pro.Mail.iOS` and its UIKit projects, and Android scenarios in `src/s00pro.Mail.Android` (its Debug `ControlsGallery` activity shows the Android controls).

See [agent guidance](AGENTS.md) for build, resource ownership, and verification rules. Build evidence does not replace manual lab checks.
