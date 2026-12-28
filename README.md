# Labsoft Helper — Phase 0

A standalone VB.NET Windows Forms demo with a **WPF tutorial overlay**, targeting **.NET Framework 4.8**. Select **Start tutorial**, then **New Patient**, type `John`, press **Tab**, and select **Save**. Use fictional names only. Saving is simulated; nothing is stored.

## Prerequisites

- Windows with an interactive desktop and .NET Framework 4.8 or later to run the demo.
- A .NET SDK with MSBuild and the Visual Basic compiler (tested with SDK 10.0.301).
- The [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net48) for the 4.8 reference assemblies. The runtime alone is not enough to build. If MSBuild reports missing reference assemblies, install the pack and keep the target at `net48`.

## Restore, build, and launch

Open `Labsoft.Helper.Poc.sln` in Visual Studio with the **.NET desktop development** workload and press **F5**. To edit the form layout, select `RegistrationForm.vb` in Solution Explorer and press **Shift+F7**.

Alternatively, from PowerShell at the repository root:

```powershell
dotnet restore .\Labsoft.Helper.Poc.sln
dotnet build .\Labsoft.Helper.Poc.sln -c Release --no-restore
Start-Process .\Labsoft.Helper.Poc\bin\Release\net48\Labsoft.Helper.Poc.exe
```

No NuGet packages, external assets, or services are required.

## Project structure

`Labsoft-Helper.md` contains the project brief. The root solution `Labsoft.Helper.Poc.sln` contains one project in `Labsoft.Helper.Poc/`:

- `Labsoft.Helper.Poc.vbproj` and `Program.vb` — framework settings, the WinForms entry point, and attachment of one tutorial coordinator per form.
- `RegistrationForm.vb` — draft state, validation, simulated save, and registration outcomes. The form does not reference the tutorial runner or the overlay.
- `RegistrationForm.Designer.vb` — control declarations, styling, and layout for the WinForms designer.
- `TargetLookup.vb` — per-form bindings for `Patient.New`, `Patient.FirstName`, and `Patient.Save`. `Locate` returns a read-only `TargetSnapshot` with screen bounds, availability, and a reason when unavailable.
- `TutorialCoordinator.vb` — Start/End, session subscriptions, target lookup, overlay lifetime, and helper error handling.
- `TutorialRunner.vb` — three in-memory instructions and the outcomes that advance or rewind them. Only `PatientSavedSuccessfully` completes the final step.
- `GuideView.xaml` — a transparent WPF window containing the target outline, arrow, progress, and instruction.
- `GuideView.xaml.vb` — native window ownership, click-through behavior, placement, and the 250 ms WPF animation.

## How the overlay works

WinForms owns the message loop, input, validation, and tutorial controls. Starting a tutorial creates one WPF window owned by the registration form. The overlay does not activate, take clicks, or use global always-on-top behavior. **End tutorial** stays on the WinForms form. Ending or completing a run hides the overlay; restarting reuses it, and closing the host destroys it.

The coordinator forwards registration outcomes to the runner. On a step change it resolves the target ID and passes a snapshot to the guide. Layout and availability changes trigger a fresh lookup without advancing the tutorial. If the target is hidden or disabled, the guide hides until it becomes available again.

The overlay covers the host's client area. It converts the window position from screen pixels to WPF device-independent units and offsets the snapshot's bounds by the client area's screen origin. A `Viewbox` keeps drawing coordinates in client pixels. The outline moves to the new target immediately; the arrow and callout slide from their current position.

If tutorial setup fails, the form still opens for ordinary practice. If lookup or rendering throws during a session, the coordinator detaches the observer and discards the overlay. It traces the exception type without recording field values. Validation and saving stay on the form's normal path. Select **Start tutorial** to retry with a fresh overlay and a blank draft.

## Verification

After a Release build, run the smoke test from the repository root on an interactive Windows desktop. Keep the test window unobstructed and the mouse still during the run.

```powershell
powershell.exe -NoProfile -STA -File .\tests\OverlaySmoke.ps1
```

Add `-Capture` to save desktop captures of the form's client area to `%TEMP%\Labsoft-overlay-*.png`. The test briefly brings its own form forward, then restores normal window stacking before checking native hit tests. It uses the compiled form, WinForms control events, and keyboard processing, not physical mouse clicks.

The smoke test also checks live snapshot geometry, hidden and disabled targets, recovery on availability changes, and cleanup. It deliberately closes the WPF window before Save, then checks that the simulated save finishes and a new tutorial can start.

Verified on Windows at 96 DPI: Debug built with Visual Studio 2022 MSBuild and Release with the .NET SDK. The smoke test passed for ownership, click-through, input focus, motion, alignment, validation, completion, cancellation, restart, move/resize, maximize, minimize/restore, and close. Desktop captures of all three steps, a minimum-size window, and a validation error were visually checked against the original layout.

## Manual testing checklist

- [ ] Launch. First name and Save are disabled. Start twice. Only one guide appears, beside New Patient, with step 1 of 3.
- [ ] Select New Patient. Watch the guide glide beside First name without covering it, moving the system cursor, or interrupting typing.
- [ ] Enter spaces and press Tab. Check for an inline error and step 2. Save must not complete the tutorial.
- [ ] Enter `J` and pause. Stay on step 2. Finish `John` and press Tab. Confirm the pointer moves to Save and Save has focus.
- [ ] Return to the field, clear it, and select Save. Check that the draft stays open and guidance returns to First name. Enter `John` and press Enter to advance again.
- [ ] Select Save. The guide disappears and “Tutorial complete. No record was stored.” appears once. Start again and complete a fresh run using Tab.
- [ ] End the tutorial during motion and again while editing. The guide disappears immediately without saving. Continue editing and save without guidance.
- [ ] Move, resize, minimize, restore, and close the window during a run. Check alignment and clipping, and confirm no guide remains on the desktop.
- [ ] Click through the visible callout and outline. Switch to another application and back. The guide should never take focus, float over other applications, or appear as a separate taskbar entry.

## Known limitations

One form, one in-memory draft, and one fixed walkthrough. Placement assumes the targets are direct children of the form with room on the right for the callout. Nested or scrolling controls, modal dialogs, mixed-DPI displays, multiple monitors, and assistive technology have not been validated. This demo does not connect to Labsoft or persist data.

## Recommended improvements before Phase 1

- Observe a hands-on run with a user. Check instruction clarity, perceived motion, keyboard navigation, and accessibility at different display scales.
- Confirm the real workflow and identify reliable draft, validation, and successful-save signals with the Labsoft team.
- Test overlay positioning near screen edges, on nested controls, and across form and dialog transitions before integrating with Labsoft.
