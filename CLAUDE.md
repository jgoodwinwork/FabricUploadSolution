# Working rules for this project

C# .NET 10 OneStream solution for uploading files to Fabric (OneLake)

- Application `Integration`, Workspace `xCust_Kantar_Fabric_Integration`
  (namespace prefix `Fabric`), Maintenance Units `Code (FABINT)` and
  `Fabric Integration (FABINT)`, Assembly `IntCode` (C#, in `Code (FABINT)`).
  The workspace `wsAssemblyService` is `IntCode.ServiceFactory`.
- `XFProject\` (workspace extract) and `Export\` (UI export) are for rebuilding
  the workspace. Never edit them by hand, and keep them in `.osignore` so they
  are never pushed into the assembly.

The specification is in `PLAN.md`. Consult it rather than inferring intent.

These rules apply to every session, not just the first.

---

## Ask, don't assume

**This is the most important rule here.**

If you don't know something, stop and ask. A question costs me thirty seconds;
an assumption baked into the code costs us both far more later.

Don't search the web for OneStream API signatures, infer behaviour from a
method's name, or write speculative code with a comment saying you weren't sure.
I know the BRApis well and very likely have an example I can hand you. If you
are unclear about any BRApi or OneStream API, ask: I'll give you the details
or point you to the source. The platform source in `C:\ClaudeDevelopment\Source`
is read only, and you don't search it unless I tell you to.

Ask about:

- Any OneStream API: signature, arguments, return type, behaviour
- Anything the plan doesn't cover, or covers ambiguously
- Any case where two reference projects do the same thing differently

If you think something in the plan is wrong or could be done better, say so
before implementing it. Don't silently deviate.

---

## Keep it simple

**This solution must read as if I wrote it.** I have to support it.

- **The file list in `PLAN.md` is a ceiling, not a starting point.** Do not add
  files, classes, interfaces, models, layers, wrappers or abstractions that are
  not in it. If you think one is needed, say why and wait.
- No design patterns I haven't already used in the reference projects.
- Follow the source project named for each file in `PLAN.md`. Match its
  structure, naming and style.
- Bring across only the members a step needs. No "might be useful later" code.
- Prefer a straightforward method over a clever one.

### Comments

- Match my level: `#region` blocks and short `//` comments on what a line or
  block does.
- No XML doc essays, no long explanatory paragraphs, no comments that restate
  the obvious at length.
- No references to `PLAN.md`, `CLAUDE.md` or chat decisions in code comments.
  The code ships to a customer.

---

## Keep replies short

**Summary first, detail only when I ask.**

- Default to about four sentences. No multi-section or multi-heading replies.
- Say what you did or found, then stop. Don't list every change, file or line.
- Don't paste code back to me unless I ask. I'll open the file.
- Offer more detail in one line instead of including it "just in case".
- One step or one question per reply, then wait.
- If I say "too long", compress immediately for the rest of the session.

---

## Work in small steps

- **One file per turn.** A single file, or a single edit to one file.
- Before each step, say which file and what will be in it, then wait.
- Stop after each step and wait for confirmation. Don't chain steps.

Follow the build order in `PLAN.md` unless told otherwise.

---

## Pushing to OneStream

- **Never push to OneStream without asking me first and getting confirmation.**
  No exceptions, including small fixes and retries after a failed push.
- Before asking, say what will be pushed and to which application.
- Before every push, assert the server and application (`Integration`) and
  abort on mismatch.
- Use the `ods` skill for project setup, referenced assemblies and pushing. If
  you're unsure how it works, ask.

## Testing

- **Never test anything that uploads to or lists Fabric (OneLake).** It is the
  customer's environment. I do all of that testing myself; you tell me what to
  run and what to look for.

---

## Settings

- **`SolutionSettings`:** fixed settings (method names, parameter lists, grid
  rows list, auth providers, debug flag, process name).
- **`LogMessages`:** message text written to logs and returned in errors.

Don't move a setting between these without asking.

---

## Technical constraints

- No NuGet packages or third-party DLLs. The OneStream APIs and .NET only.
- Don't use Newtonsoft.Json.
- UK English in comments and messages.

---

## Reference material is strictly read only

**Write files in the `KantarFabric` folder only. Nowhere else, ever.**

Reference projects are in
`C:\Users\JohnGoodwin\OneDrive - Onestream Software LLC\Developer\DeveloperStudio\MyRepo`:
`MasterDrilling`, `NaspersFPA` and `SecuritySync`. They are live solutions. No creating, editing,
renaming, moving, reformatting or deleting anything in them, for any reason. If
something there looks wrong, say so and stop.

- **Read in place. Do not copy files across.** Write each class fresh in this
  project's namespace, with only what the current step needs.
- `HelperMethods` differs between projects. Don't merge them. Bring across only
  the methods a step needs.
- If you spot useful code not named in the plan, say so and wait.
- If a reference project conflicts with the plan, the plan wins, but tell me.

Current status, test results and anything out of sync are in `PROGRESS.md`. Read it first.
