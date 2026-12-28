# Labsoft Helper | Architecture and implementation guide

**Start here.** Phase 0 is implemented in this repository as a standalone proof of concept. Do not start Phase 1 unless the user requests it. The product MVP remains an embedded tutorial feature in production Labsoft. Both use **VB.NET Windows Forms on .NET Framework 4.8** with a **transparent WPF overlay**.

Labsoft users should be able to learn a workflow by doing it at their own pace. An animated pointer moves to the next control and explains what to do. The user keeps the mouse and keyboard. The guide waits for the application to confirm the result. A richer mascot can later replace the pointer without changing how the workflow runs.

## Two priorities for every change

1. **Build one extensible framework for several operating modes.** A tutorial can show where to enter a first name. Voice can focus that same field and enter “John”. An AI assistant can later propose the same operation. Each mode uses the same target ID, live application context, and outcome signals. Add behavior by composing these capabilities. Keep speech, prompts, and animation out of business logic.
2. **Keep Labsoft independent and easy to debug.** Limit host changes to startup wiring, a small binding for each participating form, and any missing outcome signals. The application owns permissions, validation, navigation, and persistence. It must continue to work when the helper is disabled, cancelled, or unavailable. Use interfaces at real boundaries and keep the path from an event to a visible response short enough to step through in a debugger.

## Confirmed architecture

Treat these decisions as settled across phases. Revisit a decision only when a later iteration demonstrates a concrete limitation. Record the failing scenario, evidence, impact, and smallest proposed change before replacing it. Names and signatures below are illustrative. The architectural responsibilities are intentional.

| Decision | What it enables | Design consequence |
| --- | --- | --- |
| Embedded application integration | Locate live controls and observe or invoke real Labsoft behavior | Bind directly to registered controls and existing operations inside the process. Avoid screen matching, fixed coordinates, and synthetic input. |
| Transparent WPF overlay | Animate a pointer or mascot, highlight targets, and show text above WinForms | Keep one passive visual layer separate from the host UI. Prove focus and click-through behavior in Phase 0. |
| Command-based action execution | Reuse permitted actions across voice, demonstrations, and AI | Route every helper-initiated application action through a typed, allowlisted command. Tutorial guidance needs no authority to execute actions. |
| Event-driven state monitoring | React equally to mouse, keyboard, and future commands | Advance on verified outcomes for the active workflow. Timers may animate the pointer but never decide when a step is complete. |

### How the pieces fit

```mermaid
flowchart TD
    T["Tutorial engine"] -->|Locate and observe| Q["Read-only interaction API"]
    T -->|Present step| P["WPF guide"]
    V["Voice interpreter"] --> C["Command dispatcher"]
    A["AI proposal and review"] --> C
    C -->|Resolve and check| R["Scoped control registry"]
    Q --> R
    R --> B["WinForms bindings"]
    C -->|Execute approved action| B
    B --> H["Existing Labsoft forms and operations"]
    H -->|Outcome| E["Application event adapter"]
    E --> T
    E -->|Result| C
```

The arrows show runtime calls and notifications. Production forms do not reference the tutorial engine, voice stack, or overlay. The integration code connects them. The read-only API and command API are two views of the interaction engine. Only an operating mode that performs actions receives the command API.

Phase 0 uses the same responsibilities at demo scale. `Program` attaches one `TutorialCoordinator` to the training form. The coordinator owns the in-memory runner, a form-local `TargetLookup`, and the WPF `GuideView`. The registration form publishes outcomes and does not reference the runner or the overlay. There is no command API yet.

## Delivery plan and operating modes

| Phase | User-visible feature | Build in this phase | Completion evidence |
| --- | --- | --- | --- |
| 0 · Proof of concept · implemented | Follow one three-step tutorial on a training form | One WinForms sample, three registered targets, live lookup, outcome events, in-memory runner, coordinator, transparent WPF guide | A user can complete, correct, cancel, and restart the exercise without input interference. |
| 1 · MVP | Choose a predefined tutorial inside Labsoft | Form bindings, scoped registry, read-only interaction API, event adapter, JSON definitions, session lifecycle, production overlay behavior | One real workflow works across its forms, including errors, with the helper enabled or disabled. |
| 2 · Voice | Navigate, dictate, correct, and optionally follow a tutorial by voice | Command dispatcher, explicit action handlers, speech input, phrase mapping, dictation state, review | “New patient → first name → John” works with and without a running tutorial. |
| 3 · AI assistant | Ask for guidance or propose several actions in natural language | Intent interpretation, limited tool descriptions, proposed steps, validation, review and execution through the existing dispatcher | The assistant can offer a matching tutorial or complete an approved sequence and halt safely if context changes. |

Two more modes can reuse these pieces. **Voice-assisted tutorials** combine the Phase 1 observer and Phase 2 executor. **Demonstration mode** could use a predefined command sequence in an isolated training environment with fictional data. Neither requires a second tutorial engine. Keep demonstration playback out of the production tutorial release.

## Phase 0 — Standalone proof of concept

**Current answer:** A transparent WPF pointer can follow real WinForms targets and respond to outcomes while the host keeps clicks and focus, and a failed name check leaves the tutorial incomplete. Native hit tests passed. A physical click counted exactly once remains a manual check. The current implementation is in `Labsoft.Helper.Poc/`.

### Keep the first build small

- This repository is dedicated to the proof of concept. Keep `Labsoft.Helper.Poc.sln` at the root and its single standalone VB.NET WinForms project in `Labsoft.Helper.Poc/`. Leave production Labsoft untouched.
- Target **.NET Framework 4.8** exactly. In a classic `.vbproj`, use `<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`. For an SDK-style project, use `<TargetFramework>net48</TargetFramework>`. Use only APIs available on this target.
- Check for MSBuild, the Visual Basic build tools, and .NET Framework 4.8 reference assemblies on Windows. If the reference assemblies are missing, document the .NET Framework 4.8 Developer Pack prerequisite and keep the target unchanged.
- Use built-in WinForms and WPF assemblies in the same sample project. Use fictional data in memory. No database, network services, external artwork, microphone, or additional packages.
- Build one resizable demo form with **Start tutorial**, **End tutorial**, **New Patient**, **First name**, **Save**, and an inline status label. Start with the name field and Save disabled. Allow enough space beside controls for a short callout. Label the form “Training demo — no records are stored.”

### One walkthrough

Starting the tutorial resets the demo to a blank, idle registration and displays step 1. The callout shows progress as “Step 1 of 3”.

| Step and target | What the guide says | What the demo does | When to advance |
| --- | --- | --- | --- |
| 1 · `Patient.New` | Select New Patient to begin. | Open an in-memory draft and enable First name and Save. | The draft is open and the controls are ready. |
| 2 · `Patient.FirstName` | Enter a first name, such as John, then press Tab. | Check the trimmed value when the field loses focus or the user presses Enter. Show an inline error for blank input. | The user has finished editing and the name is valid. |
| 3 · `Patient.Save` | Select Save to finish the practice registration. | Revalidate the draft. On success, report a simulated save and mark the draft complete. | The demo emits `PatientSavedSuccessfully` for this draft. |

After success, hide the moving guide and show “Tutorial complete. No record was stored.” Allow another run. If the name is cleared before saving, show the error, return guidance to the field, and keep the draft open. A click alone cannot complete the tutorial. Ending the tutorial should immediately remove guidance without saving, closing the app, or disabling ordinary form use.

### Current implementation decisions

- **Startup.** `Program.Main` creates the registration form, then attaches one coordinator. If attachment fails, the form still opens for ordinary practice, Start tutorial is disabled, and the status says the tutorial is unavailable.
- **Demo form.** `RegistrationForm` owns draft state, validation, and simulated saving. It publishes `DraftOpened`, `FirstNameAccepted`, `FirstNameInvalid`, and `PatientSavedSuccessfully`. Those names match the earlier sample meanings of ready, accepted, rejected, and saved. The form does not create the runner, lookup, or overlay, and it does not handle Start or End.
- **Coordinator.** `TutorialCoordinator` is the integration point. It handles the host Start and End buttons, asks the form to reset the training draft on Start, subscribes to outcomes before the first instruction, resolves the current target, and owns overlay lifetime. Layout, move, resize, visibility, DPI, and target-control changes trigger a fresh lookup. They do not advance the tutorial.
- **Bindings and lookup.** `TargetLookup` keeps one dictionary per training form for `Patient.New`, `Patient.FirstName`, and `Patient.Save`. `Locate` returns a read-only `TargetSnapshot` with outer screen bounds from `parent.RectangleToScreen(target.Bounds)`, availability, and a reason of `Missing`, `Hidden`, or `Disabled`. A disabled target still reports its bounds. The lookup listens for enabled, visible, location, size, and parent changes, and it never returns a control. There is no global registry, database, or discovery scan.
- **Tutorial runner.** `TutorialRunner` uses the three in-memory steps above. Only the current step can consume an outcome. `FirstNameInvalid` on the Save step returns guidance to First name. The runner raises `StepChanged` and `Completed`. The coordinator is the only subscriber.
- **Guide view.** `GuideView` is a transparent, non-activating WPF window owned by the form. The overlay covers the host client area. `ShowStep` receives a `TargetSnapshot`, instruction, and progress. It draws an outline, pointer, callout, and step count, and animates the callout for about 250 ms. Placement currently puts the callout to the right of the target. If the snapshot is unavailable, or the host is hidden or minimized, the guide hides. Start and End remain on the host. Native click-through, ownership, `WS_EX_TRANSPARENT`, `WS_EX_NOACTIVATE`, `WS_EX_TOOLWINDOW`, and DPI conversion stay in the renderer. The native window is created on the first `ShowStep`, after the coordinator can close it if initialization fails.
- **Session lifetime.** Ending or completing a run unsubscribes from registration outcomes and hides the overlay. Restarting reuses the same native window. Closing or disposing the host releases the bindings and destroys the overlay. A failed lookup or render detaches the session and discards the broken window. The next Start creates a fresh overlay.
- **Failure isolation.** Tutorial setup, lookup, and rendering run behind the coordinator or startup boundary. A helper exception is traced by type only, guidance stops, and registration, validation, and saving continue. Application errors are not swallowed.

The current runtime path is: host outcome → coordinator → runner → coordinator lookup → snapshot → WPF guide. Control availability and geometry can refresh the guide without changing the step.

Phase 0 still uses ordinary user input. The command architecture remains confirmed for later execution. Phase 1 and later still own the dispatcher, speech, AI, JSON loader, production Labsoft changes, extra projects, session tokens, and the formal `IInteractionReader` and `IGuideView` interfaces.

### Current Phase 0 state

Implemented:

- One SDK-style project targeting `net48`, with WinForms and WPF, STA startup through `Program`, and only built-in assemblies plus an explicit `mscorlib` reference for the net48 XAML compiler.
- One resizable training form with Start tutorial, End tutorial, New Patient, First name, Save, and an inline status label. First name and Save start disabled. The caption is “Training demo — no records are stored.”
- Coordinator, lookup, runner, and overlay as described above.
- README build and launch instructions, plus `tests/OverlaySmoke.ps1`.

Verified on this Windows machine at 96 DPI:

- Debug built with Visual Studio 2022 MSBuild. Release built with the .NET SDK.
- The Release smoke test passed 58 checks. Those checks covered ownership, click-through routing, focus, motion, alignment, validation, correction, completion, cancellation during animation, restart, move, resize, maximize, minimize, restore, close, live snapshot geometry, hidden and disabled targets, recovery when a target becomes available again, a forced renderer failure during Save, restart after that failure, and binding cleanup.

Still unverified or intentionally out of Phase 0 scope:

- A physical mouse click through the overlay, counted exactly once. The smoke test checks `WindowFromPoint` and invokes buttons with `PerformClick`.
- Counting `Completed` events, counting subscriptions, and End while the pointer is settled and waiting for input. Those remain manual checks.
- Hands-on usability, accessibility, nested or scrolling controls, modal dialogs, mixed DPI, multiple monitors, and hiding when another application takes foreground ownership.
- Callout placement currently assumes the target is a direct child of the form with room on the right. The lookup already reports screen bounds, so later placement work can stay in the renderer.

Known demo limits that Phase 1 still needs to replace: one form, one in-memory draft, one fixed walkthrough, Start resets the training draft, and the coordinator still talks to this specific form type.

### Phase 0 acceptance checklist

- [x] The project targets .NET Framework 4.8. Debug and Release built on Windows. The README lists prerequisites and restore, build, and launch commands from the repository root.
- [x] Start shows the pointer beside New Patient. The system cursor stays put. The guide is a transparent owned WPF window. Native hit testing reaches the underlying control through painted and empty overlay areas. The guide moves between steps and leaves the active input focused. A physical exactly-once click remains a manual check.
- [x] Entering only spaces and pressing Tab leaves the tutorial on step 2. Typing the first letter of “John” does not advance it.
- [x] Entering “John”, pressing Tab, and selecting Save completes the run and shows the completion message. Clearing the name before Save keeps the draft open and restores guidance to First name. Exactly-once completion counting remains a manual check.
- [x] Moving, resizing, maximizing, and restoring keep the guide aligned. Minimizing hides it. Closing the host destroys it.
- [x] End works during animation. Starting twice or restarting after completion reuses one guide. End while waiting for input remains a manual check.
- [x] A hidden or disabled target hides the guide until that target is available again.
- [x] A renderer failure during Save stops guidance and still allows the simulated save to finish. A later Start creates a working overlay.

The remaining manual items are listed in the README.

## Phase 1 — Embedded tutorial MVP

After the demo is accepted, inspect the production startup path, navigation, forms, custom controls, and save logic. Pick one real tutorial and identify the existing signals that prove each step. Patient registration is the running example. Real Labsoft control names, required fields, and event availability must be checked in the codebase.

### 1. Keep the integration small

Start with **one helper class library** targeting .NET Framework 4.8 and a thin integration layer inside Labsoft. Folders describe responsibilities. Create more assemblies only when a dependency, deployment need, or test boundary justifies one.

| Location | Owns | Must stay independent of |
| --- | --- | --- |
| `Labsoft/HelperIntegration/` | Startup hookup, per-form bindings, mappings to existing application events, Help menu entry | Tutorial progression, animations, speech parsing |
| `Labsoft.Helper/Core/` | Target IDs, context, observation contracts, interaction results, later command contracts | Concrete forms, WPF objects, patient models |
| `Labsoft.Helper/WinForms/` | Scoped registrations, live lookup, UI-thread access, adapters for supported controls | Individual tutorial scripts and recognition providers |
| `Labsoft.Helper/Tutorials/` | Step definitions, JSON validation, session state, event matching | Concrete controls and drawing |
| `Labsoft.Helper/Rendering/Wpf/` | Overlay ownership, placement, highlights, pointer animation, instruction text | Application permissions, validation, persistence |
| `Labsoft.Helper.Tests/` | State transition tests with fake targets, events, and presenter | Running Labsoft or a database |

Labsoft references the helper library. The library never references the Labsoft executable. Specific host bindings can live in a companion partial class or a small integration class that receives the relevant references. Leave designer-generated files alone. Keep the host's existing click handlers and keyboard paths intact. Do not add `If tutorialRunning Then ...` to ordinary validation or save code.

At startup, construct the required objects explicitly and wire a single entry point such as **Help → Tutorials**. On form creation, attach only participating bindings. On disposal, detach them. Prefer existing form and business events. If a successful save is invisible outside a handler, add one narrow outcome notification after the existing success path. Never infer persistence from the Save button or duplicate the save logic inside the helper.

### 2. Control registry and WinForms adapters

The registry answers “Which live control represents this logical target in the current window?” A tutorial references `Patient.FirstName` even if the developer renames `txtFirstName`. Bind control references once. Resolve location, visibility, and enabled state each time they are needed.

| Stable ID | Example host control | MVP observation | Possible later operations |
| --- | --- | --- | --- |
| `Patient.New` | `btnNewPatient` | Available and registration becomes ready | `Invoke` |
| `Patient.FirstName` | `txtFirstName` | Editable, focused, or accepted by the form | `Focus`, `SetValue` |
| `Patient.DOB` | `dtpDOB` | Visible and date validated | `Focus`, typed `SetValue` |
| `Patient.Gender` | `cmbGender` | Selection accepted | `Focus`, `Select` by stable option key |
| `Patient.Save` | `btnSave` | Enabled and current draft saved | `Invoke` after review |

Phase 0 currently binds the three demo controls in `TargetLookup` for one training form and returns snapshots from `Locate`. The production registry should keep that form-scoped, read-only result and add multi-form keys, duplicate rejection, and disposal. Illustrative binding code follows. In production, register each control with the form that actually owns it.

```vb
' Retain this scope as a field for the lifetime of this form instance.
Private _scope As IRegistrationScope

Private Sub AttachHelper(registry As ControlRegistry)
    _scope = registry.ForForm(Me)
    _scope.Register("Patient.New", btnNewPatient)
    _scope.Register("Patient.FirstName", txtFirstName)
    _scope.Register("Patient.Save", btnSave)
End Sub

Private Sub DetachHelper()
    If _scope Is Nothing Then Return
    _scope.Dispose()
    _scope = Nothing
End Sub
```

- Key registrations by form instance and logical ID. Reject duplicates in the same scope. Two registration windows may each have a first name field. Never pick the first match across the process.
- Keep form lifetime separate from tutorial lifetime. Closing a form removes its bindings. Ending a tutorial only removes session subscriptions and presentation. Reopening a form creates a fresh scope.
- Track the current owner window, active modal dialog, and opaque draft token. Bind to an expected child dialog when navigation succeeds. Pause on unrelated dialogs or ambiguous targets. Invalidate pending work when its original context disappears.
- Start with a standard WinForms control adapter. Add specialized adapters only when a real control requires one, such as a menu item or grid cell. Unsupported capabilities should return a clear result. Keep voice aliases in the voice mapping so tutorial definitions stay language-independent.
- A registration can reveal availability and location without disclosing field contents. Add value access only for a demonstrated need. Never scan or serialize the entire form.

### 3. Interaction engine and API

The interaction engine is the shared entry point for working with registered targets. It resolves scope, checks availability, and invokes an appropriate adapter on the WinForms UI thread. Mode code never looks up `Controls("txtFirstName")` or manipulates raw handles. The renderer receives a snapshot of the visible target and instruction.

| Consumer | API examples | Contract |
| --- | --- | --- |
| Tutorials and later modes | `Locate(context, id)`, `IsAvailable(context, id)` | Return current bounds and capability state, or a reason such as hidden, disabled, missing, or ambiguous. |
| Tutorial session | `Observe(context, handler)`, `IsSatisfied(context, condition)` | Return a disposable subscription and query known application state, including work already completed. |
| Guide presenter | `MoveTo(bounds)`, `Highlight(bounds)`, `Say(text, progress)`, `Hide()` | Change visuals only. A combined `ShowStep` method is sufficient for the demo. |
| Authorized action modes, Phase 2 onward | `Invoke`, `Focus`, `SetValue`, `Select` via `ExecuteAsync` | Check an explicit command against the current scope and target capabilities before calling host code. |

Keep separate interfaces for observation, rendering, and execution. For example, a tutorial session depends on `IInteractionReader` and `IGuideView`. Introduce `ICommandDispatcher` with the first action mode. Suggested contracts below show the intended boundary. Keep Phase 0 limited to the members it actually uses.

```vb
Public Interface IInteractionReader
    Function Locate(context As InteractionContext, targetId As String) As TargetSnapshot
    Function IsSatisfied(context As InteractionContext, condition As String) As Boolean
    Function Observe(context As InteractionContext,
                     handler As Action(Of ApplicationSignal)) As IDisposable
End Interface

Public Interface IGuideView
    Sub ShowStep(target As TargetSnapshot, instruction As String,
                 stepNumber As Integer, stepCount As Integer)
    Sub Hide()
End Interface

Public Interface ICommandDispatcher
    Function ExecuteAsync(command As HelperCommand,
                          cancellation As CancellationToken) As Task(Of CommandResult)
End Interface
```

`InteractionContext` identifies the active workflow and window. `TargetSnapshot` contains current geometry, availability, and a reason if blocked. `ApplicationSignal` carries the outcome name and correlation tokens. Do not return a WinForms control from these core interfaces. Re-resolve stale geometry on layout changes. Use ordinary .NET events and explicit delegation before introducing messaging infrastructure.

### 4. Event-driven application state

Separate an **intent**, such as invoking Save, from an **outcome**, such as the host reporting that persistence succeeded. Mouse, keyboard, and future speech should all trigger the same business path.

| Observed signal | Meaning | Helper response |
| --- | --- | --- |
| New Patient clicked | User attempted to open a draft | Continue waiting until the expected form is ready. |
| `RegistrationFormReady` | An expected draft exists and its controls are usable | Adopt the new scope and show First name. |
| `TextChanged` | User is still editing | Keep the instruction visible. |
| `FirstNameAccepted` | The host finished validation successfully | Show the next applicable step. |
| `FirstNameRejected` | Current value is invalid, possibly after an earlier edit | Guide the user back to the field. Preserve the draft. |
| `SaveFailed` | The application could not save | Keep the tutorial active and let the host explain the error. Never retry automatically. |
| `PatientSavedSuccessfully` | The current draft actually saved | Complete the matching session exactly once. |

For asynchronous operations, compare the expected scope, workflow token, and operation ID where available. A delayed success from another window or an old session must have no effect. Capture signals before triggering commands so synchronous events cannot be missed. Deliver state transitions serially on the UI thread. Always dispose subscriptions and ignore queued callbacks for cancelled sessions.

### 5. Tutorial definitions and engine

The **definition** describes the user's task. The **engine** manages one live session. The **presenter** draws the current step. The Phase 0 array and the MVP JSON loader should produce the same basic step model.

```json
{
  "schemaVersion": 1,
  "id": "patient-registration",
  "title": "Register a patient",
  "steps": [
    {
      "target": "Patient.New",
      "instruction": "Select New Patient.",
      "advanceWhen": "RegistrationFormReady"
    },
    {
      "target": "Patient.FirstName",
      "instruction": "Enter the patient's first name, then press Tab.",
      "advanceWhen": "FirstNameAccepted"
    },
    {
      "target": "Patient.Save",
      "instruction": "Review the details, then select Save.",
      "advanceWhen": "PatientSavedSuccessfully"
    }
  ]
}
```

This is an abbreviated MVP definition. Include all required fields when mapping the actual workflow. Observe success for the active registration only. A validation error, failed persistence, or save in a different window must leave the current tutorial incomplete. Keep tutorial definitions free of executable code and patient data.

Load trusted local definitions. Check the schema version, unique tutorial IDs, required step fields, known target IDs, and supported conditions before starting. A known target may belong to a form that has not opened yet. Treat that differently from a misspelled ID. Map named conditions to explicit host predicates or events. Never evaluate arbitrary expressions or execute commands from tutorial JSON.

#### Session algorithm

1. **Start.** Validate the definition and prerequisites. Create a fresh session token and subscribe to the relevant context. Production tutorials must preserve existing work. Only the fictional demo resets a draft on Start.
2. **Resolve.** Check whether a known state already satisfies the current step. If so, move forward once per satisfied condition. Otherwise locate the target. Wait for an expected form, tab, or layout event if it is temporarily unavailable. Give the user an explanation and an exit when blocked.
3. **Present.** Send current bounds, instruction, and progress to the guide. Continue listening while the pointer moves. A fast user can complete the step during animation.
4. **Observe.** Match a signal to the session, expected form or transition, draft, and current condition. On each event apply at most one transition. Recheck already-completed steps using independent state checks. Reject stale or duplicate signals.
5. **Recover.** On invalidation, return to the specific prerequisite. When another dialog becomes active, hide the guide until the expected context resumes. If the original draft closes, cancel or offer a restart. Never switch silently to another draft.
6. **Finish or cancel.** Stop animation, remove session subscriptions, release transient references, and hide the overlay. A tutorial cancellation never cancels an application save already underway.

Keep the runner small enough to test with a fake event source and a presenter that records its last instruction. For the first workflow, an index, session status, and a few named transition handlers are enough. Add general branching only after another real workflow needs it.

### 6. Transparent WPF guide over WinForms

Keep the existing WinForms message loop and STA UI thread. Use a WPF `Window` with `WindowStyle=None`, `AllowsTransparency=True`, a transparent background, `ShowActivated=False`, and `ShowInTaskbar=False`. Assign the WinForms owner handle through `WindowInteropHelper.Owner` before showing the guide. Avoid a globally topmost window. Keep any native interop in the renderer.

- **Input.** The pointer, halo, and bubble are passive. Configure native click-through and non-activation on the overlay handle when initialized. For a layered window, check `WS_EX_TRANSPARENT` and `WS_EX_NOACTIVATE` while preserving existing styles. Verify clicks through painted pixels as well as empty space. WPF element hit testing alone does not prove that clicks reach another window. Keep interactive controls on the host or a separate accessible surface.
- **Position.** Use `control.RectangleToScreen(control.ClientRectangle)` for a standard target. Translate the screen rectangle into the overlay's local WPF coordinates with the correct DPI transform. Choose a nearby side with enough room, keep text inside the working area, and leave the active field readable. Recompute when the host moves, scrolls, resizes, or changes DPI. Phase 0 currently uses the snapshot's outer screen bounds, converts the overlay origin with the WPF device transform, and places the callout on the right. Adaptive side selection remains Phase 1 work.
- **Animation.** Use a simple WPF transform and easing. Stop a previous animation before moving to a new target. The presenter may later support pointing, talking, waiting, and celebrating. Keep the actual mouse cursor independent.
- **Lifetime.** Hide when the owner minimizes or Labsoft loses foreground ownership. Rebind to the expected active form or modal dialog before resuming. Release layout handlers and the window when done. Keep normal keyboard access and a visible exit throughout the tutorial. Phase 0 currently hides on minimize, End, completion, and an unavailable target. Ending hides and reuses the overlay. A helper failure or host close destroys it. Foreground-loss hiding remains Phase 1 work.

Implementation references from Microsoft include [WPF owner handles](https://learn.microsoft.com/en-us/dotnet/api/system.windows.interop.windowinterophelper.owner), [window transparency](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.allowstransparency), and [layered-window input behavior](https://learn.microsoft.com/en-us/windows/win32/winmsg/window-features#layered-windows).

### MVP release checks

- [ ] With the helper disabled, registration, validation, permissions, hotkeys, and saving behave as before. A missing tutorial or overlay failure removes guidance without interfering with the host.
- [ ] A second tutorial using existing targets and conditions can be added through JSON alone. Unknown targets or conditions produce actionable diagnostics.
- [ ] Test fast input, duplicate events, validation failure, failed save, retry, closing and reopening the form, and two drafts in separate windows. Confirm only the intended session advances.
- [ ] Test a modal dialog, a hidden tab, scrolling, mixed DPI, multiple monitors, minimize and restore, and keyboard-only completion. No orphan guide or duplicate handlers remain.
- [ ] Log session ID, step ID, target ID, event name, and transition reason for debugging. Exclude field values, patient identifiers, screenshots, transcripts, and raw audio. Catch helper failures at the integration boundary without suppressing normal Labsoft errors.

## Phase 2 — Command execution, voice navigation, and dictation

Introduce a command dispatcher **before** connecting a microphone. Exercise the dispatcher with direct calls in a test harness. The speech interpreter then needs only a transcript, current mode, and the actions available in the current context.

### Executing an action

A command specifies an action kind, target ID, expected context, optional typed argument, and a correlation ID. The dispatcher resolves the current target on the UI thread, checks availability, permissions, supported operations, and confirmation requirements, then calls the registered handler. The host still enforces its own rules. A command cannot grant access to a disabled function or bypass validation.

| Operation | Example | Adapter behavior and evidence |
| --- | --- | --- |
| `Invoke` | `Patient.New` | Call the existing host action or use the enabled button's `PerformClick()`. Wait for the corresponding ready signal. |
| `Focus` | `Patient.FirstName` | Use the normal focus path and verify focus actually moved. If validation blocked navigation, keep the current field. |
| `SetValue` | `Patient.FirstName` with “John” | Apply the value through the host's editing and binding path. Preserve validation and distinguish a proposed edit from accepted data. |
| `Select` | `Patient.Gender` | Resolve a supported option key, apply the selection, and verify the result. |
| `Invoke` | `Patient.Save` | Review the current draft, require confirmation tied to that draft, invoke once, and await the real save result. |

For example, the voice mode can use the same target as the guide. These snippets illustrate two separate consumers. The dispatcher rechecks the context even if the target was available when the guide last drew it.

```vb
' Tutorial mode, when entering a step
Dim target = reader.Locate(context, "Patient.FirstName")
If target.IsAvailable Then
    guide.ShowStep(target, "Enter a first name, then press Tab.", 2, 3)
End If

' Voice mode, inside its own asynchronous handler
Dim command = HelperCommand.Focus(context, "Patient.FirstName")
Dim result = Await dispatcher.ExecuteAsync(command, cancellation)
If result.FocusConfirmed Then BeginDictation(context, "Patient.FirstName")
```

Represent dispatched, succeeded, rejected, failed, cancelled, and unknown outcomes distinctly. A timeout after dispatch is an unknown result. Check the host before attempting another save. Never replay a write automatically. If a form changes between recognition and execution, reject the stale command.

### Speech example

| Spoken input | Interpretation | Expected behavior |
| --- | --- | --- |
| “New patient” | `Invoke(Patient.New)` | Run the same permitted action as the button and wait for registration to be ready. |
| “First name” | `Focus(Patient.FirstName)` | Resolve the active form, confirm focus, then show a listening indicator. |
| “John” | `SetValue(Patient.FirstName, "John")` | Apply one dictated value through the normal editing path and return to command mode. |

Start with explicit phrase mappings and single-utterance dictation. Bind each utterance to the form, draft, and field active when listening began. Discard late results if that context changes. Preserve permissions, validation, and ordinary application error handling. Require review before a voice-initiated save. Avoid logging speech, transcripts, and patient values. Evaluate local recognition and privacy requirements before handling real data.

Add commands for correction, spelling, undo where supported, and stopping recognition. Restrict selection mode to available options. If the user says “May” while dictating a last name, treat it as data. If confidence is low or a target is ambiguous, ask for clarification. Test the interpreter with text inputs first. A language model is unnecessary for this phase.

**Combined mode example.** The tutorial highlights New Patient. The user says “new patient”. The dispatcher asks Labsoft to open a draft. The existing `RegistrationFormReady` signal advances the tutorial. Neither the interpreter nor the dispatcher increments the tutorial step. The same sequence works when the user clicks the button.

## Phase 3 — AI assistant

An assistant can choose a tutorial for “How do I register someone?” or propose actions for “Start a registration for John Smith.” In the second case it might propose opening a draft and filling two fields. The application must first expose both fields as permitted targets. An unsupported or uncertain target requires clarification.

1. Expose a small catalog of permitted operations, argument types, and human-readable descriptions. Provide only the context necessary for the task.
2. Convert the request into a proposed sequence using those operations. Show what will change and obtain the appropriate review. Keep the default for “How do I…?” requests in guidance mode.
3. Validate each operation independently through the same dispatcher as voice. After opening a form, wait for readiness and resolve its actual scope before proposing or applying field changes.
4. Stop on unexpected state, ambiguous patient identity, permission denial, validation failure, or cancellation. Require explicit confirmation before persistence. Report only verified outcomes.

No direct model access to controls, SQL, arbitrary code, or unrestricted UI automation. Evaluate handling of patient information before connecting a model or speech provider. Use fictional records in development. Model and speech vendors, a visual tutorial authoring tool, database-backed definitions, and richer character artwork remain open decisions.

## Maintainability test for future changes

| If the next request is… | The expected change is… |
| --- | --- |
| Rename a textbox | Update the host binding. Keep the logical ID and tutorial definitions stable. |
| Add another tutorial using known actions | Add a definition and tests. No form edits. |
| Add a custom grid target | Implement one adapter and register it for the relevant form. |
| Replace the pointer with a character | Change the renderer and its assets. Keep the runner intact. |
| Add a spoken alias | Update the voice mapping. Keep the registry and existing click handler unchanged. |
| Diagnose a missed step | Trace the host outcome, scope match, condition evaluation, and presenter call in that order. |

Avoid a global service locator, reflection-based command discovery, an external event bus, a plugin framework, or one project per class. Extract a new interface when it isolates host or rendering details, supports a concrete second implementation, or makes a difficult behavior testable.

## Initial Cursor prompt

Attach this file to a new Cursor Agent chat in a local Windows workspace.

```text
Read @Labsoft-Helper.md. Phase 0 is already implemented in Labsoft.Helper.Poc. Inspect the current code, README, and Phase 0 state in this brief. Leave production Labsoft untouched. Keep the working tutorial, lookup snapshots, coordinator, and click-through WPF overlay. Stop unless a later phase is requested.

If asked to change Phase 0, keep one net48 project, in-memory steps, built-in assemblies, and fictional data. Keep the form as the owner of draft, validation, and save outcomes. Keep lookup, runner, overlay, and failure handling separate from the form. Advance on validated outcomes. Support correction, cancellation, cleanup, and restart. Diagnose any remaining WPF limitation instead of substituting another renderer.

Build, fix errors, and run the Phase 0 checks available to you. Report what changed, what passed, what still needs a Windows desktop, and any evidence that challenges a confirmed decision. Do not start the dispatcher, JSON loader, voice, or AI.
```
