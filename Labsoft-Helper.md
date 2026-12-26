# Labsoft Helper

**Current assignment — Phase 0 only.** Build a small, standalone Windows demo of one guided workflow. The MVP and voice sections explain design choices for later work. Stop after the proof of concept and its verification.

## Product context

Production Labsoft is a VB.NET Windows Forms application targeting **.NET Framework 4.8**. Both the demo and the MVP must target that same framework. The helper should teach users by guiding them through real tasks at their own pace. A small animated mascot, initially a drawn pointer, moves beside the next control and displays a short instruction. The user keeps control of the mouse and keyboard. The helper watches for the expected outcome before advancing.

The first product release will run predefined tutorials. A later release may let a user speak commands and dictate values, even when no tutorial is running. The shared pieces are stable names for controls, knowledge of the active form, and reliable signals about what happened. The mascot presents information. It should never decide that a task succeeded.

## Phase 0 — Proof of concept

**Question to answer:** Can a moving pointer guide someone through a form without obscuring controls, stealing focus, or advancing on a failed action?

### Keep the first build small

- This repository is dedicated to the proof of concept. Keep `Labsoft.Helper.Poc.sln` at the root and its single standalone VB.NET WinForms project in `Labsoft.Helper.Poc/`. Leave production Labsoft untouched.
- Target **.NET Framework 4.8** exactly. In a classic `.vbproj`, use `<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`. For an SDK-style project, use `<TargetFramework>net48</TargetFramework>`. Use only APIs available on this target.
- Check for MSBuild, the Visual Basic build tools, and .NET Framework 4.8 reference assemblies on Windows. If the reference assemblies are missing, document the .NET Framework 4.8 Developer Pack prerequisite and keep the target unchanged.
- Use built-in WinForms and drawing APIs. Use fictional data in memory. No database, network services, external artwork, microphone, or additional packages.
- Build one resizable demo form with **Start tutorial**, **End tutorial**, **New Patient**, **First name**, **Save**, and an inline status label. Start with the name field and Save disabled. Reserve space beside the controls for the guide. Label the form “Training demo — no records are stored.”

### One walkthrough

Starting the tutorial resets the demo to a blank, idle registration and displays step 1. Show progress such as “1 of 3” in the callout.

| Step and target | What the guide says | What the demo does | When to advance |
| --- | --- | --- | --- |
| 1 · `Patient.New` | Select New Patient to begin. | Open an in-memory draft and enable First name and Save. | The draft is open and the controls are ready. |
| 2 · `Patient.FirstName` | Enter a first name, such as John, then press Tab. | Check the trimmed value when the field loses focus or the user presses Enter. Show an inline error for blank input. | The user has finished editing and the name is valid. |
| 3 · `Patient.Save` | Select Save to finish the practice registration. | Revalidate the draft. On success, report a simulated save and mark the draft complete. | The demo emits `PatientSavedSuccessfully` for this draft. |

After success, hide the moving guide and show “Tutorial complete. No record was stored.” Allow another run. If the name is cleared before saving, show the error, return guidance to the field, and keep the draft open. A click alone cannot complete the tutorial. Ending the tutorial should immediately remove guidance without saving, closing the app, or disabling ordinary form use.

### Suggested implementation

1. **Demo form** owns the draft, validation, and save simulation. It publishes simple events such as `DraftOpened`, `FirstNameAccepted`, and `PatientSavedSuccessfully`. The form remains usable without a tutorial.
2. **Target lookup** maps the three logical IDs above to the live controls using a small dictionary. Keep control names, coordinates, and event handlers out of the step definitions.
3. **Tutorial runner** holds three in-memory steps, each with a target ID, instruction, and completion condition. One active session is enough. Subscribe before showing the first instruction. Ignore unrelated events and stop listening on completion or cancellation. A single event must never advance two steps.
4. **Guide view** draws a distinctive pointer, step count, and short message. A small borderless owned WinForms window shown without activation is a good first option. Keep it beside the target. If window behavior slows the prototype, use a painted region in reserved form space and document that true overlay behavior remains untested. Keep End tutorial on the main form.

Use a short, nonblocking animation between targets, for example a WinForms timer and elapsed time over roughly 250 ms. Recalculate the destination from live control bounds when the host moves or resizes. Use screen coordinates for a separate window and client coordinates for an embedded view. Cancel any previous animation when the step changes. Do not move the system cursor, simulate clicks, use fixed desktop coordinates, or sleep on the UI thread.

### Phase 0 acceptance checklist

- [ ] Verify the `.vbproj` targets .NET Framework 4.8 and build it on Windows. The README lists prerequisites and exact restore, build, and launch commands from the repository root.
- [ ] Start shows the pointer beside New Patient. The real pointer stays put. The guide moves visibly between steps and leaves the active input usable.
- [ ] Entering only spaces and pressing Tab leaves the tutorial on step 2. Typing the first letter of “John” does not prematurely advance it.
- [ ] Entering “John”, pressing Tab, and selecting Save completes exactly once. Clearing the name before Save prevents success and restores guidance to the name field.
- [ ] Moving or resizing the form keeps the guide aligned. Minimizing or closing the host hides the guide.
- [ ] End works during animation and while waiting for input. Starting twice or restarting after completion leaves one guide and no duplicate event handlers.

Record which checks actually ran. If no interactive Windows desktop is available, document the remaining manual checks separately from the build result.

## Phase 1 — MVP for Labsoft

Once the demo is accepted, keep the .NET Framework 4.8 target and inspect Labsoft’s startup model, forms, custom controls, and validation paths. Select one real workflow with the product owner. Patient registration is the running example. The identifiers and event names in this brief are illustrative.

| Component | MVP responsibility |
| --- | --- |
| WinForms integration | Register targets per live form instance, resolve visible and enabled controls, observe real application outcomes, and unregister disposed forms. |
| Tutorial engine | Load predefined steps, wait for the right form or dialog, check current state before advancing, and handle cancellation and recovery. |
| Presentation | Animate the pointer, highlight the target, show instructions and progress, and provide an accessible way to exit. |
| Tutorial definitions | Store stable IDs, instructional text, and named completion conditions in versioned JSON. Resolve names through known handlers. |

Prefer direct integration with Labsoft's source. A transparent, non-activating WPF overlay owned by the active form is the leading rendering option. Evaluate it against the prototype and the host framework before committing. Keep passive visuals click-through and put interactive navigation on a separate surface. Test form transitions, scrolling, hidden tabs, modal dialogs, DPI changes, multiple monitors, and focus restoration. Avoid global always-on-top behavior.

### Example MVP tutorial definition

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

The real workflow may have additional required fields. Observe success for the active registration only. A validation error, failed persistence, or save in a different window must leave the current tutorial incomplete. Keep tutorial definitions free of executable code and patient data.

## Phase 2 — Optional voice navigation and dictation

Reuse the same target IDs and application events. Give the tutorial read-only access to targets and outcomes. Add an explicit command dispatcher for speech when needed. It can operate independently of the tutorial.

| Spoken input | Interpretation | Expected behavior |
| --- | --- | --- |
| “New patient” | `Invoke(Patient.New)` | Run the same permitted action as the button and wait for registration to be ready. |
| “First name” | `Focus(Patient.FirstName)` | Resolve the active form, confirm focus, then show a listening indicator. |
| “John” | `SetValue(Patient.FirstName, "John")` | Apply one dictated value through the normal editing path and return to command mode. |

Start with explicit phrase mappings and single-utterance dictation. Bind each utterance to the form, draft, and field active when listening began. Discard late results if that context changes. Preserve permissions, validation, and ordinary application error handling. Require review before a voice-initiated save. Avoid logging speech, transcripts, and patient values. Evaluate local recognition and privacy requirements before handling real data.

Voice and mouse input should produce the same application events, so either can satisfy a tutorial step. No language model is required for these commands. Future options include a tutorial recorder, richer mascot animations, and natural-language commands. Leave those decisions open.

## Initial Cursor prompt

Attach this file to a new Cursor Agent chat in a local Windows workspace.

```text
Read @Labsoft-Helper.md and implement Phase 0 only. Build the standalone VB.NET WinForms demo targeting .NET Framework 4.8, matching production Labsoft. Check the workspace, MSBuild, VB build tools, and 4.8 reference assemblies first. If prerequisites are missing, keep the 4.8 target, write the project files, and report what is needed to build. Leave existing Labsoft code and solution files untouched.

Implement the three-step walkthrough, animated pointer, validation, cancellation, and restart. Keep the tutorial runner, target lookup, and guide view simple and separate. Use the acceptance checklist in the brief. Defer MVP integration, JSON loading, WPF, speech, and AI.

Create the files, build the project, fix build errors, and run the checks available in this environment. Add a short README with exact Windows build and launch commands and a manual test checklist. Report the files changed, how to run the demo, what passed, and anything still unverified. Stop after Phase 0.
```
