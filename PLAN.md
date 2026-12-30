# KantarFabric — Plan

## 1. Goal

KantarFabric uploads to Microsoft Fabric (OneLake) from OneStream in two ways:

- **File upload:** an existing file from the OneStream file share.
- **Data extract:** `BRApi.Import.Data.FdxExecuteDataUnit` into a DataTable, then
  a DataFrame, then parquet, streamed to OneLake.

It works today but is a POC-era build in an older style: Global, Debug and Config
instances, an active-instance selector, Newtonsoft, an older RestClient and
hard-coded FDX settings. The aim is to bring it in line with MasterDrilling and
BankSFTP **without rewriting what works**, add a Data Extract page (Scenario and
Time into the DM step) and a Fabric Files page, and hand it over through
GitHub with an XF Project for rebuilding the workspace.

**This is built from my existing code.** Every file below names the project it
comes from. Stay close to it. Any idea, improvement or deviation is put to me
first, before any code is written.

---

## 2. Structure

Application `Integration`, workspace `xCust_Kantar_Fabric_Integration` (namespace
prefix `Fabric`), maintenance units `Code (FABINT)` and
`Fabric Integration (FABINT)`, assembly `IntCode`. The local folder is the
source of truth; `Export\` is an older UI export kept for reference.

The file list is a ceiling. Nothing is added without my approval.

| File | Source |
|---|---|
| `Constants/SolutionSettings.cs` | MasterDrilling layout. Global/Debug instance, `ParamFlag`, `SettingsType`, active-instance and key-name settings and the hard-coded FDX members removed. DM step names, log process names and file name parts added |
| `Constants/ConfigConstants.cs` | MasterDrilling layout: OAuth and `DATA_URL` keys, `FDX_*` keys, `DEBUG_PROCESS_FILE_UPLOAD` / `DEBUG_PROCESS_DATA_EXPORT`, `ApiRequiredKeys`, `FdxRequiredKeys`, `SecretKeys`, `BooleanKeys` |
| `Constants/LogMessages.cs` | Kept; messages adjusted per step |
| `Configuration/IntegrationConfig.cs` | MasterDrilling (`System.Text.Json`). Debug, global and instance-name methods removed |
| `Enums/ProcessType.cs` | MasterDrilling: `FileUpload = 1`, `DataExport = 2`. Replaces `Configuration/ConfigEnums.cs` |
| `Extensions/DataTableExtensions.cs` | MasterDrilling `ToDataTable<T>` only (needed to drop Newtonsoft) |
| `Helpers/SimpleLogger.cs` | MasterDrilling (`SetDebug`, `LogFatal`) |
| `Helpers/HelperMethods.cs` | Kept, trimmed to the members used: `GetParameterNameWithCode`, `GetBoolOrDefault`, secrets, parameters, `ValidateKeysExist`, `GetGroupsAdminFolder`, `GetScenarioType`. `IsValidJson` and the active-instance helpers removed |
| `REST/RestClient.cs` | MasterDrilling structure: constructor checks, retries that also catch `HttpRequestException` / `TaskCanceledException`, `RestClientException`. `GetAccessToken` kept. `UploadFileStream` becomes `UploadStream(Stream, url)`. List-paths GET added for the Files page |
| `REST/RestClientException.cs` | MasterDrilling |
| `Processes/Automation.cs` | Split into `FileUpload()` and `DataExport()` with a shared private upload. `DataExport()` writes to a file by default, or stays in memory with `Memory=True`. Config read per instance. Second constructor `(si, workspaceId)` and `ListOneLakeFiles()` for the Files page (BankSFTP `SftpProcesses` pattern) |
| `Dashboards/Components/ComponentController.cs` | MasterDrilling. `SetActiveInstance` removed |
| `Dashboards/DynamicGrids/ConfigGrid.cs` | MasterDrilling |
| `Dashboards/DynamicGrids/GridValidation.cs` | MasterDrilling, plus the FDX member checks in section 3 |
| `Dashboards/XFBR/XFBRController.cs` | `GetActiveInstanceName` replaced by the OneLake folder label (BankSFTP `GetDownloadDir`), which shows only the folder, not the URL or IDs. FDX settings and selected time labels for the Data Extract page (`xCust_Bawag`) added in step 13 |
| `DataAdapters/NavigationMenuAdapter.cs` | MasterDrilling |
| `ServiceFactory/ServiceFactory.cs` | MasterDrilling |
| `ServiceFactory/FactoryServices/ComponentService.cs` | MasterDrilling; `SetActiveInstance` route removed |
| `ServiceFactory/FactoryServices/DashboardService.cs` | MasterDrilling. The onload also sets the scenario and time filter back to their defaults (step 13) |
| `ServiceFactory/FactoryServices/DataSetService.cs` | MasterDrilling, plus the `ListOneLakeFiles` route (BankSFTP) |
| `ServiceFactory/FactoryServices/DMStepService.cs` | MasterDrilling switch on the two step names |
| `ServiceFactory/FactoryServices/DynamicGridService.cs` | MasterDrilling |
| `ServiceFactory/FactoryServices/XFBRService.cs` | The OneLake folder label route, then the two Data Extract page labels (step 13) |

`KantarFabric.csproj` keeps the `OneStream.Platform.ReferenceAssemblies` 9.4
package. `Newtonsoft.Json` is removed, and `Parquet.Net` too if confirmed
unused.

### Dashboard objects (XF Project, `Fabric Integration (FABINT)`)

- **Remove:** the Debug and Global settings pages, Set Active Instance, the
  Select Instance combo (`cbx_IntegationInstance_FABINT`) and its
  `1100_ConfigSelector_FABINT` dashboard, `lbl_ActiveInstance_FABINT`,
  `btn_SftpTestConn_FABINT`, and the `IntegrationActiveInstance`,
  `IntegrationKeyName` and `ParamFlag` parameters.
- **Settings pages:** navigation sets the instance. Each page passes it as a
  literal parameter value, the way the Debug page passed `SettingsType`, and
  shows the same grid:
  - API Settings (`1000_Config_Settings_FABINT`):
    `IntegrationInstance_FABINT=1`.
  - Data Extract Settings (new, replaces Debug Settings):
    `IntegrationInstance_FABINT=2`.
- **Keep:** the `IntegrationInstance_FABINT` parameter, default 1.
- **Grid deletes:** turned on in `dg_ConfigSettings_FABINT` for testing only
  (`AllowDeletes` and `ShowRemoveRowButton`), and turned off again in step 15.
- **Add:** the Data Extract page (step 13) and the Fabric Files page (step 14),
  with their nav items. Data Extract (`3000_Data_Extract_FABINT`) is the default
  page. It does not use the page instance.
- **Seed JSON:** the 8888 debug key moves to instance 1, the instance 2 keys are
  added and the trailing `{}` is removed.
- **Rename the DM sequences (step 12):** `Upload File To Fabric (POC1)` becomes
  `Upload File To Fabric`, and `Export And Upload To Fabric (POC2)` becomes
  `Export And Upload To Fabric`.
- **DM steps (step 12):** one per process. `UploadFileToFabric` is kept for the
  file upload and `ExportAndUploadToFabric` is added for the data extract, with
  its sequence pointed at it.
- **DM parameters (step 12):** `Instance` and `Type` are removed from both
  sequences and from the code. The file upload passes `Filename`; the data
  extract passes `Scenario`, `Time` and optionally `Memory`.
- **Dashboard sequence (step 13):** `Export And Upload To Fabric Db` runs the same
  step with no parameters of its own, because a sequence's own values override the
  ones a button passes. `Export And Upload To Fabric` keeps its values, for Data
  Management, scheduling and `Memory=True`.

---

## 3. Configuration split

The `ProcessType` value is the instance number. There is no active instance and
no Global (9999) or Debug (8888) instance.

| Instance | Keys |
|---|---|
| 1 `FileUpload` (API Settings page) | OAuth keys, `DATA_URL`, `DEBUG_PROCESS_FILE_UPLOAD`, `DEBUG_PROCESS_DATA_EXPORT` |
| 2 `DataExport` (Data Extract Settings page) | `FDX_CUBE`, `FDX_ENTITY_FILTER`, `FDX_CONS_MEMBER`, `FDX_VIEW_MEMBER`, `FDX_DATA_FILTER` |

The data extract reads instance 1 for the connection and its debug key, and
instance 2 for FDX. Both debug keys are kept together in instance 1.
Parallel count, remove no data, file prefix and timestamp format stay in
`SolutionSettings`. Secrets stay in Cloud Administration Tools; the grid holds
secret names only.

### Grid validation (on save)

- Boolean and secret keys, as MasterDrilling.
- **Instance 2:** consolidation and view members with MasterDrilling's
  `BRApi.Finance.Members.GetMember` call, and the cube with
  `BRApi.Finance.Cubes.GetCubeInfo`. The entity filter and data filter only have
  to be filled in.

---

## 4. File upload flow

Unchanged in behaviour. The DM step passes `Filename`, read from
Groups/Administrators, and the file is sent with `UploadStream` using a
`FileStream`.

Both processes check that the `DATA_URL` folder exists before the upload, because
OneLake would create a missing one. The data extract checks before running FDX.

---

## 5. Data extract flow

1. The DM step receives `Scenario` and `Time` as name-value pairs, and
   optionally `Memory=True`.
2. FDX runs with the instance 2 settings and the Scenario and Time passed in.
3. DataTable → DataFrame → parquet stream. The DataTable and DataFrame are
   released before the upload.
4. The upload depends on `Memory`:
   - **Not passed, or not `True` (default):** the parquet is written to a file
     in Groups/Administrators, uploaded from a `FileStream`, then deleted. It is
     also deleted if the upload fails.
   - **`Memory=True`:** the parquet stream goes straight to OneLake, with no
     file.

   Both use `UploadStream`. Create, append and flush each retry; the stream is
   rewound for a retried append.

Volumes: up to ~8M rows × ~20 columns, ~46 MB parquet.

### File name

`onestream2-d-<yyyyMMdd>-facts_<Scenario>_<Time>-<yyyyMMdd_HHmmss>.parquet`

`onestream2-d` is fixed text. Both dates come from one UTC run time. Scenario
and Time are used as passed in, without `S#` / `T#`. Time is normally a single
member (`2026M1`) or one member filter (`2026.Base`), but the user can pick
several. Characters that aren't safe in a file name or URL are replaced with `_`
(step 12).

---

## 6. Dashboard pages

- **Data Extract:** laid out like the `Data Export To Oracle` dashboard (app
  `Integration`, workspace `xCust_Bawag`, maintenance unit `Oracle`), without
  the account filter or the task status:
  - A line showing the cube, entity filter, cons and view, read from instance 2
    of the grid with an XFBR. A missing setting shows as blank, so the page
    still opens.
  - Scenario combo, bound to a delimited list parameter with the scenarios
    hardcoded for now: `Actual` and `ACTUAL_CY_BUDRate` (default).
  - Select Time Filter button, which opens the member filter builder (`T#`),
    with the chosen filter shown beside it.
  - Export/Upload button, which executes `Export And Upload To Fabric Db` directly
    so OneStream shows its own progress window, as MasterDrilling's
    `btn_Workflow_Import_INT` does. Arguments: `{<sequence>}{Scenario=|!<param>!|,Time=[|!<param>!|]}`. It does
    not pass `Memory`, so the page always uses the file route.

  The time filter is left to the user, so it can hold more than one member. The
  DM step fails with a clear message if Scenario or Time is empty (or only `T#`).
  The scenario and time go back to their defaults when the solution is opened, not
  when moving between pages.
- **Fabric Files** (`4000_Fabric_Files_FABINT`): like BankSFTP's Files page. Lists
  the `DATA_URL` folder, files only, no recursion: Name / Size (KB) / Last
  Modified (UTC). List only. OneLake returns up to 5,000 items a call, so every
  page of results is read. It has no debug key of its own and uses
  `DEBUG_PROCESS_FILE_UPLOAD`.

---

## 7. Project setup and deployment

- `.osignore` keeps `XFProject/` and `Export/` out of the assembly; the csproj
  has `<Compile Remove="XFProject\**" />`.
- `XFProject\xCust_Kantar_Fabric_Integration.xfproj` extracts the whole
  workspace. Re-extract at the end of the build.
- GitHub: private repo `jgoodwinwork/FabricUploadSolution`, branch `main`.

### Pushing during the build

Never push without my confirmation. Before every push, assert the server and
application (`Integration`) and abort on mismatch. `validate` and
`preview-push .` first.

### Testing

Nothing that uploads to or lists Fabric is run by Claude. I run those tests;
each test step says what to run and what to check.

**Settings pages (step 10):**

| # | Do | Check |
|---|---|---|
| 1 | Open API Settings | Instance 1 keys only |
| 2 | Select Data Extract Settings | Title changes, `FDX_*` keys only |
| 3 | Switch between the two several times | The grid changes every time |
| 4 | Close on Data Extract Settings, reopen | Opens on the default page (Data Extract since step 13), and API Settings has instance 1 keys |
| 5 | On each page change a value and save, switch away and back, then reopen | The new value is kept and the other page is unchanged |
| 6 | On each page add a test key, save, then delete it and save | It only shows on the page it was added to, and is gone after the delete |
| 7 | On each page add a key that is already there | "already exists", nothing saved |
| 8 | Save an empty value on each page | Rejected, nothing saved |
| 9 | API Settings: a debug key that is not True/False, a secret that is not in CAT | Each rejected with its own message |
| 10 | Data Extract Settings: a cube, cons member and view member that do not exist | Each rejected with its own message |
| 11 | Put the valid values back and save | "Configuration Saved" |

Claude extracts the workspace to scratch before and after, and compares the
stored JSON: each row has the right instance number, only instances 1 and 2 are
there, and nothing else changed.

The debug keys are only saved at this point. They take effect in step 12.

**File upload and data extract (step 12):** run from the DM sequences, by me only.

| # | Do | Check |
|---|---|---|
| 1 | Run Upload File To Fabric with a file in Groups/Administrators | The file is in OneLake with the same size, and the original is still in the folder |
| 2 | Run it with a file name that does not exist | Fails with "not found" and a fatal log |
| 3 | Run it with `Filename` blank | Fails with "was not supplied" |
| 4 | Run Export And Upload To Fabric with `Memory` blank | The parquet is in OneLake with the right name, and no parquet is left in Groups/Administrators |
| 5 | Open the parquet from test 4 | The row count matches the number in the debug log |
| 6 | Run it with `Memory=True` | The log says "memory", and the row count matches test 4 |
| 7 | Run it with a time filter such as `T#2026.Base` | The name has `2026.Base` |
| 8 | Run it with `Scenario` blank, then with `Time` as `T#` | Each fails straight away with "was not supplied" |
| 9 | Run it with a scenario that does not exist | Fails with "not found" |
| 10a | Change the folder in `DATA_URL` to one that does not exist, then run both sequences | Both fail with "OneLake folder not found", the data extract before FDX runs, and no folder is created |
| 10b | Change the lakehouse ID in `DATA_URL`, then run both sequences. Put `DATA_URL` back | Both fail with "OneLake folder not found", the uploaded file's original is still there and no parquet is left behind |
| 11 | Set each debug key to `False` and run both, then back to `True` | A log is only written when that process's key is `True` |
| 12 | Run the largest extract, with and without `Memory=True` | Both complete. Note the times |

**Data Extract page (step 13):** run by me only.

| # | Do | Check |
|---|---|---|
| 1 | Open the page | The cube, entity filter, cons and view match Data Extract Settings, the scenario is `ACTUAL_CY_BUDRate` and the time label says nothing is selected |
| 2 | Set the `Export And Upload To Fabric` defaults to `Scenario` `Actual` and `Time` `T#2026M1`. On the page pick `ACTUAL_CY_BUDRate` and a different time, then Export/Upload | The log and the file name have the page's values, not the sequence's |
| 3 | Pick `Actual` and another time, then Export/Upload | The log and the file name change to match |
| 4 | Pick more than one time member | The log has them all in the time filter |
| 5 | Open the page and click Export/Upload without picking a time | Fails with "was not supplied", and does not use the sequence's default time |
| 6 | Change a value in Data Extract Settings, then go back to the page | The settings line shows the new value |
| 7 | Open the solution, go to Data Extract Settings, then API Settings, then back | Opens on Data Extract, and each settings page has only its own keys |
| 8 | Pick a scenario and time, close the solution, then reopen it | The scenario is `ACTUAL_CY_BUDRate` and the time label says nothing is selected |

**Fabric Files page (step 14):** run by me only.

| # | Do | Check |
|---|---|---|
| 1 | Open Fabric Files | The label shows only the folder, and the grid has the name, size and last modified of each file |
| 2 | Compare it with the folder in the lakehouse | Same files and sizes, times in UTC |
| 3 | Look for a sub-folder of the `DATA_URL` folder | Not listed, and neither are the files inside it |
| 4 | Run Export/Upload on Data Extract, then go back to Fabric Files | The new parquet is listed |
| 5 | Run Upload File To Fabric, then go back to Fabric Files | The file is listed |
| 6 | Change the folder in `DATA_URL` to one that does not exist, open the page, then put it back | Fails with "OneLake folder not found", and no folder is created |

---

## 8. Build order

**Setup:**

1. CLAUDE.md fixes.
2. `.gitignore`, `.osignore`, csproj exclude.
3. osmap to the server names.
4. Connect, `validate`, `preview-push .`.
5. XF Project extract; MasterDrilling scratch extract for the automation page.
6. PLAN.md, PROGRESS.md, README.md.
7. Git: `git init`, first commit, repo created, remote added, push.

**Code (one file per turn, test after each group).** Old members stay until the
last class using them is reworked, so the project builds after every file:

8. `SolutionSettings`, `ConfigConstants`, `LogMessages`, `ProcessType` (moved out
   of `ConfigEnums`, which keeps `SettingsType` until step 10).
9. `SimpleLogger`, `HelperMethods`.
10. `DataTableExtensions`, `IntegrationConfig`, `ConfigGrid`, `GridValidation`,
    `ComponentController` / `ComponentService`, `XFBRController` /
    `XFBRService`, `DashboardService`, `DynamicGridService`,
    `NavigationMenuAdapter`, `ServiceFactory`. Remove `ConfigEnums`. Dashboard
    objects: remove the old pages and parameters,
    add Data Extract Settings, re-seed the JSON. Remove the grid and instance settings nothing uses any
    more from `SolutionSettings`. **Test the settings pages** (section 7).
11. `RestClientException`, `RestClient`.
12. `Automation` (file upload, then data export), `DMStepService`, DM steps
    and sequences. Remove the FDX members, `ExportFilePrefix`,
    `ExportFileType` and the active instance from `SolutionSettings`, and the
    debug, global and instance-name methods from `IntegrationConfig`. **Test**
    the file upload, then the extract from a sequence (section 7).
13. Data Extract page. **Test** from the dashboard.
14. List-paths in `RestClient`, `Automation.ListOneLakeFiles`, the
    `DataSetService` route and the Files page. **Test.**
15. Turn grid deletes off again in `dg_ConfigSettings_FABINT`.
    Remove Newtonsoft (and Parquet.Net if unused), remove every `TEMP-TEST`,
    check the `To be removed` blocks in `SolutionSettings`, `HelperMethods`,
    `IntegrationConfig` and `RestClient` are gone,
    re-extract the XF Project, update README and PROGRESS, commit.

### Temporary test code

Anything temporary is marked `TEMP-TEST` and removed in step 15. None
planned at the moment.

---

## 9. Open items

- Housekeeping: `.github/copilot-instructions.md`, `KantarTester` in the
  `.sln`, Parquet.Net.
