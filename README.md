# Fabric Upload Solution

A OneStream workspace assembly that uploads data from OneStream to Microsoft Fabric
(OneLake).

- Application `Integration`, workspace `xCust_Kantar_Fabric_Integration` (namespace prefix
  `Fabric`), built for C#, .NET 10 and OneStream 9.4.
- Maintenance unit `Code (FABINT)` holds the assembly `IntCode`, the source in this repo.
- Maintenance unit `Fabric Integration (FABINT)` holds the dashboards, parameters and the
  Data Management group `Automation`. The service factory is `IntCode.ServiceFactory`.

## Processes

- **File upload:** sends a file from the application's `Groups/Administrators` folder on the
  OneStream file share to OneLake. The original file is kept.
- **Data extract:** runs a data unit extract (FDX) for a Scenario and Time and uploads the result
  to OneLake as parquet. By default the parquet is written to a file in `Groups/Administrators`,
  uploaded, then deleted, even if the upload fails. With `Memory` set to `True` it is uploaded
  from memory with no file.

The extract is named `onestream2-d-<yyyyMMdd>-facts_<Scenario>_<Time>-<yyyyMMdd_HHmmss>.parquet`,
with dates in UTC. Characters that are not safe in a file name are replaced with `_`.

Both processes authenticate with an OAuth2 client credentials token and write through the OneLake
(ADLS Gen2) API. They fail if the OneLake folder does not exist, because OneLake would otherwise
create it. Failed calls are retried up to 5 times for timeouts, connection failures and the status
codes in `SolutionSettings`.

## Data Management

Group `Automation`:

| Sequence | Step | Parameters |
|---|---|---|
| `Upload File To Fabric` | `UploadFileToFabric` | `Filename` |
| `Export And Upload To Fabric` | `ExportAndUploadToFabric` | `Scenario`, `Time`, `Memory` (optional, `False` by default) |
| `Export And Upload To Fabric Db` | `ExportAndUploadToFabric` | None, used by the Data Extract page |

Use the first two to run or schedule the processes. Do not add parameters to the `Db` sequence: a
sequence's own values override the ones the page passes.

## Dashboard pages

Open `0_Frame_FABINT_OnePlace` and use the **Manage** menu:

- **Data Extract** (default): select a scenario and time filter, then **Export/Upload**. Both go
  back to their defaults when the dashboard is opened. The scenarios are a fixed list in the
  parameter `ExportScenario_FABINT`.
- **API Settings** and **Data Extract Settings:** the configuration grids below.
- **Fabric Files:** lists the files in the OneLake folder. Sub-folders are not shown and times are
  in UTC.

## Settings

All settings are stored in the parameter `IntegrationConfigData_FABINT`. Each page has its own
instance number.

| Page | Instance | Key | Value |
|---|---|---|---|
| API Settings | 1 | `OAUTH_TOKEN_URL` | OAuth token URL |
| | | `OAUTH_CLIENT_ID` | OAuth client ID |
| | | `OAUTH_CLIENT_SECRET` | Name of the secret in Cloud Administration Tools, not the secret itself |
| | | `OAUTH_SCOPE` | OAuth scope |
| | | `OAUTH_GRANT_TYPE` | OAuth grant type |
| | | `DATA_URL` | URL of the OneLake folder: `https://onelake.dfs.fabric.microsoft.com/<workspace>/<lakehouse>/Files/<folder>/` |
| | | `DEBUG_PROCESS_FILE_UPLOAD` | `True` or `False`, also used by Fabric Files |
| | | `DEBUG_PROCESS_DATA_EXPORT` | `True` or `False` |
| Data Extract Settings | 2 | `FDX_CUBE` | Cube |
| | | `FDX_ENTITY_FILTER` | Entity member filter |
| | | `FDX_CONS_MEMBER` | Consolidation member |
| | | `FDX_VIEW_MEMBER` | View member |
| | | `FDX_DATA_FILTER` | Data filter |

The cube, consolidation member, view member, secret name and debug values are checked on save.
Deletes are turned off in the grid (`dg_ConfigSettings_FABINT`).

When a debug key is `True`, each run writes its log to the OneStream error log. When it is `False`,
only failures are logged.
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
4. Create the client secret in Cloud Administration Tools, then check the values on API Settings and
   Data Extract Settings.

The load replaces the settings with the ones in the extract, so note the current values first if
the workspace already exists.

**Without `ods`, or on a platform below 9.4:** import `Export\Fabric_Upload_Solution.xml`
through the application's Load/Extract page. The export is a snapshot, so compare its assembly
source with this repo if the code has changed since.

**Keeping them current:** after a change to anything other than code, such as a dashboard or
the workspace settings, re-run `ods extract XFProject\xCust_Kantar_Fabric_Integration.xfproj`
and export the workspace XML again over `Export\Fabric_Upload_Solution.xml`. Code changes need
neither, because step 3 pushes the code.
