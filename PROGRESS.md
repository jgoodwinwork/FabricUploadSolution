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
- Last push: 2026-12-30, steps 8 to 14 (compiled, no differences afterwards).

## Where we are

**Code step 15 next,** the clean-up, re-extract and final commit. Setup and code
steps 8 to 14 are done.

The assembly on the server matches the local code. The dashboards on the server
are ahead of `XFProject\`, which is re-extracted in step 15.

### Before go-live

- The large extract (about 8M rows) has not been tested, John only has small test
  data. Run it with the customer's data, by file and with `Memory=True`, and note
  the times.

### Until step 15

- Deletes are on in the settings grid (`dg_ConfigSettings_FABINT`) for testing.
- `Export And Upload To Fabric` may still have `Scenario` as `Actual` from the
  step 13 tests. Check its values before the re-extract.

### Test OneLake

Since 2026-12-30 the config grid on the server holds John's own test OneLake
and OAuth values, not the customer's. `XFProject\` and `Export\` still hold the
customer's.

- The config JSON was rebuilt in step 10 from the server's values. Never load the
  `XFProject\` copy, it would overwrite the test values.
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
| 10. Config grid, validation, components, XFBR, dashboard clean-up | Done 2026-12-30, pushed and loaded. John ran the 11 settings page tests, all passed. Stored JSON checked afterwards: 13 rows, right instances, no leftovers. Old dashboard objects deleted in OneStream (including the unused `txtb_Process_Log_FABINT`), extract shows no broken references |
| 11. `RestClientException`, `RestClient` | Done 2026-12-30, builds locally. Retries and upload checked against a local stub server, not OneLake. `UploadFileStream` kept in a `To be removed` block until `Automation` is reworked |
| 12. `Automation`, `DMStepService`, DM steps and sequences | Done 2026-12-30, pushed and loaded. John ran the step 12 tests against the test OneLake, all passed except the large extract, which could not be run. OneLake created a missing folder on upload, so a folder check was added and tested. Old POC sequences deleted |
| 13. Data Extract page | Done 2026-12-30, pushed and loaded. John ran the page tests against the test OneLake, all passed. The first run of test 2 used the sequence's own values, so the page now has its own sequence with none. John adjusted some component sizes in OneStream, so the server has the correct version of the page |
| 14. Fabric Files page | Done 2026-12-30, pushed and loaded. Listing checked against a local stub server first, then John ran the 6 page tests against the test OneLake, all passed, including both uploads |
| 15. Clean-up, re-extract, final commit | Not started |

## Decisions

- 2026-12-30: the files page is called Fabric Files, its label shows only the
  folder, and Last Modified is in UTC.
- 2026-12-30: a DM sequence's own parameter values override the ones a button
  passes. The page runs `Export And Upload To Fabric Db`, which has none, and the
  original sequence is kept as it was.
- 2026-12-30: Data Extract is the default page. The settings pages each set their
  own instance, so this has no effect on the instance numbers.
- 2026-12-30: the scenario and time filter go back to their defaults when the
  solution is opened.
- 2026-12-30: the data extract always deletes its parquet file, including when the
  upload fails. The file upload never deletes the original.
- 2026-12-30: both processes fail if the `DATA_URL` folder does not exist.
- 2026-12-30: `GetParquetStreamAsync` returns a `MemoryStream` (confirmed by John),
  so it works with `UploadStream` and no temporary test is needed.
- 2026-12-30: navigation sets the instance. API Settings passes 1 and Data
  Extract Settings passes 2, so the Select Instance combo goes.
- 2026-12-30: the time filter on the Data Extract page is left to the user, and
  the scenarios are a hardcoded delimited list for now.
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
