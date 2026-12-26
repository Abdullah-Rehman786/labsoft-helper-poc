# Labsoft Helper — Phase 0

A standalone VB.NET Windows Forms demo targeting **.NET Framework 4.8**. Select **Start tutorial**, then **New Patient**, type `John`, press **Tab**, and select **Save**. Use fictional names only. Saving is simulated; nothing is stored.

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
- `GuideView.vb` — a non-focusable drawing surface beside the controls. A WinForms timer repaints the pointer and message over approximately 250 ms using elapsed time and live control bounds.

## Verification performed

On Windows, the solution built in Debug with Visual Studio 2022 MSBuild and in Release with the .NET SDK. The Release build reported zero warnings and errors. After the designer split, 11 form checks passed, including alignment at three window sizes, focus, validation, save, restart, and cancellation.

Before the designer split, a temporary PowerShell harness passed 31 assertions using WinForms events, control methods, and keyboard processing. Checks covered input focus, cursor position, intermediate and final pointer positions, blank and cleared names, Tab and Enter, direct Save, single completion, restart, cancellation, unguided use, move/resize, minimize/restore, and disposal during animation. The step 2 rendering was also inspected.

These were programmatic checks, not a hands-on walkthrough. A separate Windows UI Automation client reported the buttons as panes without the Invoke pattern, so the external automation walkthrough was not verified.

## Manual testing checklist

- [ ] Launch. First name and Save are disabled. Start twice. Only one guide appears, beside New Patient, with step 1 of 3.
- [ ] Select New Patient. Watch the guide glide beside First name without covering it, moving the system cursor, or interrupting typing.
- [ ] Enter spaces and press Tab. Check for an inline error and step 2. Save must not complete the tutorial.
- [ ] Enter `J` and pause. Stay on step 2. Finish `John` and press Tab. Confirm the pointer moves to Save and Save has focus.
- [ ] Return to the field, clear it, and select Save. Check that the draft stays open and guidance returns to First name. Enter `John` and press Enter to advance again.
- [ ] Select Save. The guide disappears and “Tutorial complete. No record was stored.” appears once. Start again and complete a fresh run using Tab.
- [ ] End the tutorial during motion and again while editing. The guide disappears immediately without saving. Continue editing and save without guidance.
- [ ] Move, resize, minimize, restore, and close the window during a run. Check alignment and clipping, and confirm no guide remains on the desktop.

## Known limitations

One form, one in-memory draft, and one fixed walkthrough. The guide uses reserved space, not a separate overlay; overlay activation, click-through behavior, and stacking over other windows are untested. Mixed-DPI displays, multiple monitors, and assistive technology have not been validated. This demo does not connect to Labsoft or persist data.

## Recommended improvements before Phase 1

- Observe a hands-on run with a user. Check instruction clarity, perceived motion, keyboard navigation, and accessibility at different display scales.
- Confirm the real workflow and identify reliable draft, validation, and successful-save signals with the Labsoft team.
- Decide whether the host can reserve space for guidance or needs an overlay. Define focus, positioning, and cancellation checks for that choice.
