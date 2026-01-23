# Branch Protection & PR Workflow Setup

This guide will help you set up branch protection rules to enforce PR-based workflow.

## 🎯 Why Use PRs for Solo Development?

- ✅ Review your own changes before merging
- ✅ Trigger status checks and workflows
- ✅ Create a clear release history
- ✅ Document what's changing
- ✅ Professional workflow practice

## 🔒 Setting Up Branch Protection

### 1. Navigate to Branch Protection Settings

Go to: https://github.com/brysageek/ApplicationInsightsBlazor/settings/branches

### 2. Add Rule for `main` Branch

Click **"Add branch protection rule"** or **"Add rule"**

**Configuration:**

#### Branch name pattern:
```
main
```

#### Recommended Settings:

✅ **Require a pull request before merging**
   - ☑️ Require approvals: `0` (since it's just you)
   - ☑️ Dismiss stale pull request approvals when new commits are pushed
   - ☑️ Require review from Code Owners (optional)

✅ **Require status checks to pass before merging**
   - ☑️ Require branches to be up to date before merging
   - Search and add: `build` (this is your Build and Test workflow)
   
✅ **Require conversation resolution before merging** (optional)
   - Good practice to resolve all comments

✅ **Do not allow bypassing the above settings**
   - ☑️ Do not allow bypassing the above settings
   - OR
   - ☑️ Allow specified actors to bypass (add yourself if you need escape hatch)

#### Other Settings (Optional):

- ☐ Require linear history (keeps git history clean)
- ☐ Require deployments to succeed before merging
- ☐ Lock branch (for archived branches)
- ☐ Restrict pushes (advanced)

### 3. Save the Rule

Click **"Create"** or **"Save changes"** at the bottom

## 🚦 Your New Workflow

### For Feature Development

```bash
# 1. Create feature branch from dev
git checkout dev
git pull
git checkout -b feature/my-feature

# 2. Make changes and commit
git add .
git commit -m "Add my feature"
git push -u origin feature/my-feature

# 3. Create PR to dev (for testing)
# Go to GitHub and create PR: feature/my-feature → dev
# Merge when ready

# 4. Test the pre-release
# Pushing to dev auto-publishes beta version
```

### For Stable Releases

```bash
# 1. Update version in .csproj
# Edit: src/Brysageek.ApplicationInsights.Blazor.Wasm/Brysageek.ApplicationInsights.Blazor.Wasm.csproj
# Change <Version>1.0.0</Version> to <Version>1.1.0</Version>

# 2. Update CHANGELOG.md
# Add release notes for v1.1.0

# 3. Commit and push to dev
git checkout dev
git add .
git commit -m "Bump version to 1.1.0"
git push

# 4. Create PR from dev to main
# Go to: https://github.com/brysageek/ApplicationInsightsBlazor/compare/main...dev
# Click "Create pull request"
# Title: "Release: v1.1.0"
# Fill in the PR template
# Click "Create pull request"

# 5. Review your changes
# Look at the Files changed tab
# Review the commits
# Check that Build workflow passes (green checkmark)

# 6. Merge the PR
# Click "Squash and merge" or "Create a merge commit"
# Confirm merge

# 7. Tag and create GitHub Release
git checkout main
git pull
git tag -a v1.1.0 -m "Release v1.1.0"
git push --tags

# 8. Create GitHub Release
# Go to: https://github.com/brysageek/ApplicationInsightsBlazor/releases/new
# Select tag: v1.1.0
# Auto-generate release notes from PR
# Publish release → Auto-publishes to NuGet!
```

## 📝 PR Template

A PR template has been added at `.github/pull_request_template.md`

When you create a PR, it will automatically include:
- ✅ Checklist for releases
- ✅ Version info
- ✅ Testing checklist
- ✅ Release notes section

## 🔄 Quick PR Creation

### Using GitHub CLI (if installed)

```bash
# Create PR from current branch to dev
gh pr create --base dev --title "Add new feature" --body "Description here"

# Create PR from dev to main (for release)
gh pr create --base main --head dev --title "Release: v1.1.0" --body "Release notes here"
```

### Using GitHub Web

**Option 1: After pushing a branch**
- GitHub shows a yellow banner: "Compare & pull request"
- Click it!

**Option 2: Compare page**
- Go to: https://github.com/brysageek/ApplicationInsightsBlazor/compare
- Select: `base: main` ← `compare: dev`
- Click "Create pull request"

**Option 3: From Pull Requests tab**
- Go to: https://github.com/brysageek/ApplicationInsightsBlazor/pulls
- Click "New pull request"
- Select branches and create

## ✅ Benefits You Get

1. **Status Checks**: Build must pass before merging
2. **Review Opportunity**: Look at all changes before they go to main
3. **Release History**: Each PR documents a release
4. **Rollback Easy**: Can revert a PR merge if needed
5. **Professional Practice**: Same workflow as team development

## 🎯 Example Release PR

When you create a PR from dev → main, you'll see:

✅ **Build Status Check**: Must be green  
✅ **Files Changed**: Review all code changes  
✅ **Commits**: See all commits included  
✅ **PR Template**: Checklist to ensure you didn't forget anything  
✅ **Conversation**: Leave notes for yourself (future you will thank you!)

## 🚨 What If I Need to Hotfix?

If you need to push directly to main (emergency hotfix):

1. **Option A**: Create a hotfix branch from main
   ```bash
   git checkout main
   git checkout -b hotfix/critical-bug
   # Fix the bug
   git push
   # Create PR: hotfix/critical-bug → main
   ```

2. **Option B**: Temporarily disable branch protection (not recommended)
   - Go to branch protection settings
   - Disable the rule
   - Push your fix
   - Re-enable the rule

3. **Option C**: Bypass protection (if you set up bypass for yourself)
   - You can push directly if allowed

Always prefer Option A (hotfix branch + PR)!

## 📊 Monitoring

After setup:
- Go to: https://github.com/brysageek/ApplicationInsightsBlazor/pulls
- You'll see all PRs (open and merged)
- Provides a great release history!

## 🎓 Best Practices

1. **Always work in feature branches**
   - Never commit directly to dev (use feature branches)
   - Create PRs from feature → dev for review

2. **Use dev for pre-release testing**
   - Merge features to dev
   - Test the beta version
   - When stable, PR to main

3. **Use descriptive PR titles**
   - Good: "Release: v1.1.0 - Add custom metrics support"
   - Bad: "Update stuff"

4. **Fill out the PR template**
   - Future you will appreciate the documentation

5. **Review your own PRs**
   - Click "Files changed" tab
   - Review each change
   - Leave comments if needed

## 🔗 Quick Links

- **Compare dev → main**: https://github.com/brysageek/ApplicationInsightsBlazor/compare/main...dev
- **Your PRs**: https://github.com/brysageek/ApplicationInsightsBlazor/pulls
- **Branch Settings**: https://github.com/brysageek/ApplicationInsightsBlazor/settings/branches

---

**Ready to set up branch protection?** Follow Step 1 above! 🚀
