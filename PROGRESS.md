# Progress

Last updated: 2026-12-30

## Environment

- Server: `https://os940.localhost:50011` (platform 9.4.0.18819)
- Application: `Integration`
- Workspace `xCust_Kantar_Fabric_Integration`, namespace prefix `Fabric`, solution code `FABINT`
  - Maintenance unit `Code (FABINT)`, assembly `IntCode` (C# source, pushed with `ods push .`)
  - Maintenance unit `Fabric Integration (FABINT)` (dashboards, parameters, DM group `Automation`)
  - Workspace `wsAssemblyService` is `IntCode.ServiceFactory`
- Build with `dotnet build KantarFabric.csproj`. CA1416 (Windows only) warnings
  are expected; there should be 0 errors.
- Source files are saved with CRLF line endings (no CRLF diffs on 2026-12-18).
- **Check the session before every preview, push and load:** server,
  application and that `platformVersion` is present. A clean `ods status` does
  not prove the session is alive; `ods application use Integration` does.
- MasterDrilling's `Integrations` workspace (`CSRC0152475_MasterD_v940`) was
  extracted read-only to the session scratchpad for the automation page.
- Fabric (OneLake) is the customer's environment. Only John runs tests that
  upload to or list it.
- Last push: none yet in this rework.

## Where we are

**Code step 10 next,** starting with `DataTableExtensions`. Setup and code steps 8
and 9 are done.
Nothing has been pushed to OneStream in this rework.

### Out of sync with the server

`preview-push .` on 2026-12-18 showed three files where local is ahead:

- `SolutionSettings.cs`: `FdxTimeFilter` `T#2026M1` locally, `T#2026.Base` on the server
- `GridValidation.cs`: stray `Renci` using removed locally
- `Automation.cs`: two log calls use `AppendToLoggerWithDM` with progress values locally

The step 8 and 9 files are also local only. Nothing has been pushed to OneStream since.

### Test OneLake

Since 2026-12-30 the config grid on the server holds John's own test OneLake
and OAuth values, not the customer's. `XFProject\` and `Export\` still hold the
customer's.

- **Step 10:** re-seed the config JSON from the server's current values. Loading
  the `XFProject\` copy would overwrite the test values.
- **Step 15:** put the customer's values back in the grid before the final
  re-extract, so the test values don't go into the repo.

## Setup

| Step | Status | Notes |
|---|---|---|
| 1. CLAUDE.md fixes | Done | Server names, write folder, platform-source rule. Testing rule added |
| 2. `.gitignore`, `.osignore`, csproj exclude | Done | As APIUserManagement. Stray `Renci` using removed so the build is clean |
| 3. osmap | Done | `xCust_Kantar_Fabric_Integration` / `Code (FABINT)` / `IntCode` |
| 4. Connect, validate, preview-push | Done | Validate `Ready`; preview as above |
| 5. XF Project | Done | `XFProject\xCust_Kantar_Fabric_Integration.xfproj`, 96 files extracted 2026-12-18. MasterDrilling scratch extract settled the Run button wiring |
| 6. PLAN.md, PROGRESS.md, README.md | Done | README follows APIUserManagement; processes and settings detail added in step 15 |
| 7. Git and GitHub | Done | `jgoodwinwork/FabricUploadSolution` (private, SHA-1), branch `main`. `core.longpaths` set for the XFProject paths |

## Code

| Step | Status |
|---|---|
| 8. `SolutionSettings`, `ConfigConstants`, `LogMessages`, `ProcessType` | Done 2026-12-30, builds locally. Old settings kept in a `To be removed` block and `SettingsType` kept in `ConfigEnums` until their last users are reworked |
| 9. `SimpleLogger`, `HelperMethods` | Done 2026-12-30, builds locally. Six old helpers kept in a `To be removed` block until their last users are reworked. Newtonsoft now only in `IntegrationConfig` and `ConfigGrid` |
| 10. Config grid, validation, components, XFBR, dashboard clean-up | Not started |
| 11. `RestClientException`, `RestClient` | Not started |
| 12. `Automation`, `DMStepService`, DM steps and sequences | Not started |
| 13. Data Extract page | Not started |
| 14. OneLake Files page | Not started |
| 15. Clean-up, re-extract, final commit | Not started |

## Decisions

- 2026-12-30: two DM steps, `UploadFileToFabric` and `ExportAndUploadToFabric`.
  The `Instance` and `Type` parameters are removed (step 12).
- 2026-12-30: both debug keys are kept together in instance 1; instance 2 holds
  only the five `FDX_*` keys, all required, including the data filter.
- 2026-12-30: the `(POC1)` and `(POC2)` suffixes are removed from the DM
  sequences (step 12).
- 2026-12-29: the data extract uses a file by default; `Memory=True` on the DM
  sequence keeps it in memory. The dashboard always uses the file route.
- 2026-12-18: the 9.4 reference assembly package stays in the csproj.
- 2026-12-18: the GitHub repo must be SHA-1; a SHA-256 repo rejected the push and
  was recreated.
- 2026-12-18: the Run button executes the DM sequence directly with the combo
  values as arguments, as MasterDrilling does.
