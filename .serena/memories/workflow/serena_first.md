# Serena-first rule

The owner requires Serena's tools for every tracked file of the project, not only code (`.md`, `.json`, `.http`, `.razor`, canonical JSON too), from the main session and every agent. It has been insisted on repeatedly; slips happen in long sessions and "quick" tasks.

- Read: `get_symbols_overview`, `find_symbol` with `include_body=true`, `read_file`.
- Edit: `replace_symbol_body`, `replace_content` (literal mode, then check `git diff`); new files with `create_text_file`. No built-in Read/Edit/Write and no sed or python rewrites.
- Search and list: `search_for_pattern`, `find_referencing_symbols`, `list_dir`, `find_file`; not bash grep or find.
- Bash stays for git, build, test and docker. Built-ins are fine for git-ignored paths (Serena refuses them) and files outside the project.
- Call `initial_instructions` once before touching code; put this block at the start of every implementer and reviewer brief, and reject a change made another way.
