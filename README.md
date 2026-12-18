# Fabric Upload Solution

A OneStream workspace assembly that uploads data from OneStream to Microsoft Fabric
(OneLake).

- Application `Integration`, workspace `xCust_Kantar_Fabric_Integration` (namespace prefix
  `Fabric`), built for C#, .NET 10 and OneStream 9.4.
- Maintenance unit `Code (FABINT)` holds the assembly `IntCode`, the source in this repo.
- Maintenance unit `Fabric Integration (FABINT)` holds the dashboards, parameters and the
  Data Management group `Automation`. The service factory is `IntCode.ServiceFactory`.

## Processes

- **File upload:** sends a file from the OneStream file share to OneLake.
- **Data extract:** runs a data unit extract (FDX) for a Scenario and Time, converts the result
  to parquet in memory and streams it to OneLake.

Both authenticate with an OAuth2 client credentials token and write through the OneLake
(ADLS Gen2) API. Connection and extract settings are held in the configuration grid on the
dashboard; secrets are held in Cloud Administration Tools and the grid stores their names only.

## Build and deploy

1. Build locally with `dotnet build`.
2. Deploy with the OneStream Developer Studio CLI. Before pushing, check that `ods status`
   shows the right server and the application `Integration`.
3. Run `ods preview-push .` and review the changes.
4. Push with `ods push .`.

`.osignore` keeps `XFProject/` and `Export/` out of `ods push`, and the csproj leaves
`XFProject/` out of the build. Without them, the `.cs` copies in the extract would be compiled
and pushed into the assembly.

## Rebuild from scratch

Use this to restore the workspace if it is lost, or to install it into another application.
Run the steps as a OneStream administrator.

**With Developer Studio (`ods`, platform 9.4 or later):**

1. Run `ods connect <server url>`, then `ods application use <application>`.
2. Run `ods load XFProject\xCust_Kantar_Fabric_Integration.xfproj --mode merge`. This creates
   the workspace, both maintenance units, the assembly, the dashboards and the Data Management
   group.
3. Run `ods preview-push .` and then `ods push .` from the repo root. This makes sure the assembly
   has the repo's current code rather than the extract's snapshot.
4. Enter the connection and extract settings in the configuration grid, and create the secrets
   in Cloud Administration Tools.

**Without `ods`, or on a platform below 9.4:** import `Export\Fabric_Upload_Solution.xml`
through the application's Load/Extract page. The export is a snapshot, so compare its assembly
source with this repo if the code has changed since.

**Keeping them current:** after a change to anything other than code, such as a dashboard or
the workspace settings, re-run `ods extract XFProject\xCust_Kantar_Fabric_Integration.xfproj`
and export the workspace XML again over `Export\Fabric_Upload_Solution.xml`. Code changes need
neither, because step 3 pushes the code.
