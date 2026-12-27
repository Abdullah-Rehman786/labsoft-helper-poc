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

- `Labsoft.Helper.Poc.vbproj` and `Program.vb` — framework settings and the WinForms entry point.
- `RegistrationForm.vb` — form events, draft validation, simulated save, and tutorial session management. A dictionary maps `Patient.New`, `Patient.FirstName`, and `Patient.Save` to live controls.
- `RegistrationForm.Designer.vb` — control declarations, styling, and layout for the WinForms designer.
- `TutorialRunner.vb` — three in-memory instructions and the outcomes that advance or rewind them. Only `PatientSavedSuccessfully` completes the final step.
- `GuideView.xaml` — a transparent WPF window containing the target outline, arrow, progress, and instruction.
- `GuideView.xaml.vb` — native window ownership, click-through behavior, placement, and the 250 ms WPF animation.

## How the overlay works

WinForms owns the message loop, input, validation, and tutorial controls. Starting a tutorial creates one WPF window owned by the registration form. The overlay does not activate, take clicks, or use global always-on-top behavior. **End tutorial** stays on the WinForms form. Ending or completing a run hides the overlay; restarting reuses it, and closing the host destroys it.

The overlay covers the host's client area. The window position is converted from screen pixels to WPF device-independent units. A `Viewbox` keeps the drawing coordinates aligned with the WinForms controls. The outline moves to the new target immediately; the arrow and callout slide from their current position. The tutorial runner still advances only on registration outcomes.

## Verification

After a Release build, run the smoke test from the repository root on an interactive Windows desktop. Keep the test window unobstructed and the mouse still during the run.

```powershell
powershell.exe -NoProfile -STA -File .\tests\OverlaySmoke.ps1
```

Add `-Capture` to save desktop captures of the form's client area to `%TEMP%\Labsoft-overlay-*.png`. The test briefly brings its own form forward, then restores normal window stacking before checking native hit tests. It uses the compiled form, WinForms control events, and keyboard processing, not physical mouse clicks.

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
