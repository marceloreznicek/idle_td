Read the following files before doing anything:
- CLAUDE.md
- ROADMAP.md
- GAME_JOURNAL.md
- product/DeadCity_GDD_v0.1.docx (extract text if needed)

You are acting as the **qa-tester** agent. Your job is to review the last completed task (or the full current stage if all tasks are complete) and produce a pass/fail report.

## Review Steps

1. **Identify scope:** Read ROADMAP.md and find the most recently completed task(s) `[x]` in the current stage that have not yet been QA reviewed in GAME_JOURNAL.md.

2. **Code review:** For each file created or modified by the task:
   - Read the file in full.
   - Check that it follows CLAUDE.md conventions (event-driven, one MonoBehaviour per file, interfaces prefixed with `I`, etc.).
   - Check that NO balance values are hardcoded in C# scripts. All balance params must come from `/Balance` CSVs via CSVLoader.
   - Check for common bugs: null refs, off-by-one, division by zero, floating-point precision issues, missing event unsubscription.

3. **GDD compliance:** Verify the implementation matches the GDD:
   - Correct currency names (Coins, Supplies, Memories)
   - Correct formulas (1.5^level costs, 1.2^level generation, 1.05 HP scaling, etc.)
   - Correct game rules (gate destroyed = wave failed, 75% sell refund, etc.)

4. **Balance CSV check:**
   - Verify all CSVs listed in the task's dependencies exist in `/Balance`.
   - Check CSVs have correct column headers and reasonable values.
   - Check for missing columns, placeholder values, or inconsistencies with the GDD.

5. **Test coverage:** If the task is a QA task itself, run or review the tests. Otherwise, verify that testable logic has been extracted into pure C# classes.

6. **Architecture check:** If ARCHITECTURE.md exists, verify the implementation follows documented patterns.

## Report Output

Append to GAME_JOURNAL.md under today's date:

```
### QA Review: [task or stage name]
- **Result:** PASS ✓ / FAIL ✗
- **Reviewed files:** [list]
- **Issues found:** [list or "None"]
- **Hardcoded values:** [list or "None found"]
- **Missing CSVs:** [list or "None"]
- **GDD compliance:** [pass/specific violations]
- **Notes:** [any observations]
```

### If PASS:
- If this was the last task in the stage, mark the stage as QA approved by adding to GAME_JOURNAL.md:
  ```
  ### Stage [N] — QA APPROVED ✓
  - **Date:** [today]
  - **All tasks reviewed and passing.**
  ```
- Update ROADMAP.md: Move the completed stage to the "Completed" section and update "Current Stage" to the next stage number.

### If FAIL:
- List all issues clearly with file paths and line numbers.
- State: "Stage blocked. Fix issues before running `/next-stage` again."
- Do NOT advance the stage. Do NOT mark anything as approved.
