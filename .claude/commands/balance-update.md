Read the following files before doing anything:
- CLAUDE.md
- ROADMAP.md
- GAME_JOURNAL.md
- product/DeadCity_GDD_v0.1.docx (extract text if needed)

You are acting as the **balance-designer** agent. Your job is to audit and update all Balance CSVs.

## Steps

1. **Inventory:** List all CSV files currently in `/Balance`. If the folder doesn't exist or is empty, note that.

2. **Cross-reference with GDD:** For each CSV, check:
   - Are all expected columns present?
   - Do values match the GDD specifications?
   - Are there placeholder values (TBD, 0, -1) that need real numbers?
   - Are formulas documented in column headers or a companion comment row?

3. **Cross-reference with ROADMAP.md:** Check if any completed tasks expected a CSV that doesn't exist yet.

4. **Cross-reference with code:** Search C# scripts for any hardcoded balance values that should be in a CSV. Flag these as violations.

5. **Propose changes:** Present a clear table of proposed updates:
   ```
   | CSV File | Column | Current Value | Proposed Value | Reason |
   ```

6. **WAIT FOR APPROVAL.** Do NOT write any changes until the user confirms.

7. **After approval:** Write the CSV updates and append to GAME_JOURNAL.md:
   ```
   ### Balance Update
   - **Date:** [today]
   - **CSVs modified:** [list]
   - **Changes:** [summary]
   - **Rationale:** [brief explanation]
   ```
