# Git rules – team FOXTROT (FOX-23)

These are the rules for working in this repository. They keep `main` working for everyone and make sure every change is reviewed. The short version is in the README under **Working with Git**; this file has the full details.

## The five rules

1. **Never push directly to `main`.** Every change goes through a Pull Request (PR).
2. **One Jira task = one branch = one PR.** Name the branch after the task.
3. **Every PR is reviewed and approved by another team member** before it is merged.
4. **`main` must always build and start.** Build and test your branch before you open the PR.
5. **Update Jira** when you start, open the PR and after the merge.

## Branch names

```text
<type>/FOX-<number>-<short-description>
```

| Type | When | Example |
|---|---|---|
| `feature/` | New functionality | `feature/FOX-19-coordinate-picker` |
| `fix/` | Bug fix | `fix/FOX-26-search-swedish-letters` |
| `docs/` | Only documentation | `docs/FOX-23-git-rules` |

Use lowercase words separated by hyphens.

## Commit messages

```text
<type>(FOX-<number>): <what the commit does>
```

| Type | Use for |
|---|---|
| `feat` | New functionality |
| `fix` | Bug fixes |
| `docs` | README and other documentation |
| `test` | Tests |
| `style` | CSS and layout only |
| `refactor` | Code changes that do not change behaviour |

Examples from this repository:

```text
feat(FOX-16): add site search for cities and attractions
fix(FOX-19): keep half-filled coordinates readable after saving a draft
docs(FOX-29): add project description, architecture and team workflow to README
```

Write the summary in English, in the present tense, and keep it under about 70 characters. Use the lines below it to explain *why* when that is not obvious.

## Step by step

### 1. Start a task

```powershell
git switch main
git pull origin main
git switch -c feature/FOX-XX-short-description
```

Move the Jira task to **Pågående**.

In Visual Studio: **Git → Pull**, then **Git → New Branch**, based on `main`.

### 2. Work and commit

Commit small, logical steps. Before every commit:

```powershell
git status
```

Check the list and only add what belongs to your task:

- **Never commit** `umbraco/Data/` (your database), `umbraco/Logs/`, `appsettings.Local.json`, `bin/`, `obj/` or `.vs/`. They are in `.gitignore`, but check anyway.
- **`umbraco/models/*.generated.cs`**: commit them only when you changed a Document Type on purpose. Otherwise undo the changes:

  ```powershell
  git restore umbraco-webapp/umbraco/models
  ```

- **Changed a Document Type?** Export it to `umbraco-webapp/UmbracoExports/` and commit the `.udt` file (see the README).
- **Changed the contact message table?** Add an EF Core migration and commit it (see the README, section 10).

```powershell
git add <files>
git commit -m "feat(FOX-XX): short description"
```

In Visual Studio: open **View → Git Changes**, stage the files with **+**, write the message and click **Commit Staged**.

### 3. Check before you open the PR

- [ ] The solution builds without errors.
- [ ] The site starts and the pages you changed work in **English and Swedish**.
- [ ] Tests pass: `dotnet test umbraco-webapp.Tests` (stop the site in Visual Studio first).
- [ ] Your branch is up to date with `main` (see [Conflicts](#conflicts)).

### 4. Push and open a Pull Request

```powershell
git push -u origin feature/FOX-XX-short-description
```

On GitHub, click **Compare & pull request**, with base `main`. The PR template adds a checklist; fill it in. Add a teammate under **Reviewers** and move the Jira task to **Under granskning**.

### 5. Review

The reviewer:

1. Reads the changes under **Files changed**.
2. For code changes, pulls the branch, builds it and tries it in the browser:

   ```powershell
   git fetch origin
   git switch feature/FOX-XX-short-description
   ```

3. Clicks **Review changes** and chooses **Approve** or **Request changes** with clear comments.

Review within one working day. Be specific and kind: explain what to change and why.

### 6. Merge and clean up

When the PR is approved, the author clicks **Merge pull request** and **Delete branch**. Then:

```powershell
git switch main
git pull origin main
git branch -d feature/FOX-XX-short-description
```

Move the Jira task to **Klart**.

## Conflicts

If GitHub says *"This branch has conflicts that must be resolved"*, someone changed the same files in `main`. Bring `main` into your branch and fix it locally:

```powershell
git switch feature/FOX-XX-short-description
git fetch origin
git merge origin/main
```

1. Open each file Git lists as conflicted. In Visual Studio, use **Git Changes → Merge Changes**.
2. Decide what the result should be. Keep both changes when they both belong, and **talk to the teammate** whose code you are changing.
3. Build, run the site and run the tests.
4. Commit and push. The PR updates automatically.

```powershell
git add <fixed files>
git commit
git push
```

To avoid conflicts, pull `main` often and agree in Discord before two people change the same files.

## Never do

- `git push --force` on `main` or on someone else's branch.
- Commit passwords, API keys or connection strings.
- Merge your own PR without an approval.
- Mix several Jira tasks in one PR.

## For the repository owner: protect `main`

GitHub can enforce rule 1. Under **Settings → Branches → Add branch protection rule** (or **Settings → Rules → Rulesets**), for branch `main`:

- **Require a pull request before merging**
- **Require approvals: 1**
- **Do not allow bypassing the above settings**

After that, nobody can push directly to `main`, and a PR cannot be merged without an approval.
