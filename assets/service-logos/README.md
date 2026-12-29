# Service logos

The logos of the services accounts are at (docs\widgets.md §807): Microsoft's and Google's on an account signed in to
there, on the way to add one and on its line in a widget's "Show from"; the others at the end of "Add a mail account" and
"Add a CalDAV account", for the services set up there. They are Themia's: the two drawn from the shapes in its
`BrandLogos.cs` at 64 pixels, the others the files under its `Assets/services`, unchanged, each the icon the service
publishes for itself.

Which row wears which is `Karpo.Core\ServiceLogo.cs`. `Karpo.Dock.csproj` embeds them in the exe
(`ServiceLogos.<file>`), so they show offline and no service is told that the page is looked at. `ServiceLogoTests` holds
that every file is there, worn and named here, and that the exe carries it.

| Service    | File            | Worn by                                    |
| ---------- | --------------- | ------------------------------------------ |
| Microsoft  | `microsoft.png` | a Microsoft account, Add a Microsoft account |
| Google     | `google.png`    | a Google account, Add a Google account     |
| Gmail      | `gmail.png`     | Add a mail account                         |
| iCloud     | `icloud.png`    | Add a mail account, Add a CalDAV account   |
| Yahoo Mail | `yahoo.png`     | Add a mail account                         |
| GMX        | `gmx.png`       | Add a mail account                         |
| Fastmail   | `fastmail.png`  | Add a mail account, Add a CalDAV account   |
| Nextcloud  | `nextcloud.png` | Add a CalDAV account                       |
| Synology   | `synology.png`  | Add a CalDAV account                       |

The logos are their owners' trademarks, shown only to name the service an account is at.
