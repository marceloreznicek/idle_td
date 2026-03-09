Read the following files before doing anything:
- CLAUDE.md
- ROADMAP.md
- GAME_JOURNAL.md
- product/DeadCity_GDD_v0.1.docx (extract text if needed)

Then follow these steps exactly:

1. **Check gate:** Look at ROADMAP.md for the "Current Stage" marker. If the previous stage has tasks marked `[x]` but has NOT been QA approved in GAME_JOURNAL.md, STOP and tell the user to run `/qa-check` first. Do not proceed.

2. **Find the next task:** Scan the current stage for the first unchecked `[ ]` task. If all tasks in the current stage are `[x]`, STOP and tell the user the stage is complete and needs `/qa-check` before advancing.

3. **Read the task details:** Note the owning agent, files to touch, and Balance CSV dependencies.

4. **Execute the task:**
   - Follow ALL rules in CLAUDE.md (especially: no hardcoded balance values, CSV-first for balance params, event-driven architecture, one MonoBehaviour per file).
   - If the task has Balance CSV dependencies, create or update those CSVs in `/Balance` BEFORE writing any C# code.
   - Use the owning agent's expertise and constraints as defined in `.claude/agents/`.
   - Write clean, production-quality code. No placeholders, no TODOs, no stub implementations.

5. **Mark complete:** In ROADMAP.md, change the task's `[ ]` to `[x]` and append today's date, e.g. `[x] **1.1 Create folder structure** *(2026-03-09)*`

6. **Journal entry:** Append a summary to GAME_JOURNAL.md under the current date with this format:
   ```
   ### Task [task number]: [task name]
   - **Agent:** [agent name]
   - **Files created/modified:** [list]
   - **Balance CSVs created/updated:** [list or "None"]
   - **Summary:** [1-2 sentence description of what was done]
   ```

7. **STOP.** Do NOT continue to the next task. Report what was completed and what the next task will be.
