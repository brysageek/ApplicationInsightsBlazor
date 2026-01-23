# CI/CD Setup Guide

This repository uses GitHub Actions for automated building, testing, and publishing to NuGet.org.

## 🔑 Initial Setup - Add NuGet API Key

Before the workflows can publish to NuGet, you need to add your API key as a GitHub secret:

1. **Get your NuGet API Key**:
   - Go to https://www.nuget.org/account/apikeys
   - Sign in with your Brysageek account
   - Click "Create" to generate a new API key
   - Set permissions to "Push" for your package
   - Copy the API key

2. **Add Secret to GitHub**:
   - Go to your repository: https://github.com/Brysageek/ApplicationInsightsBlazor
   - Click **Settings** → **Secrets and variables** → **Actions**
   - Click **New repository secret**
   - Name: `NUGET_API_KEY`
   - Value: (paste your NuGet API key)
   - Click **Add secret**

## 🔄 Workflows Overview

### 1. Build and Test (`build.yml`)
**Triggers:**
- Push to `main` or `dev` branches
- Pull requests to `main`
- Manual trigger

**What it does:**
- ✅ Restores dependencies
- ✅ Builds the library (Release configuration)
- ✅ Builds the sample app
- ✅ Packs the NuGet package
- ✅ Uploads package as artifact

**Status:** Runs on every push to verify the build

### 2. Publish to NuGet (`publish.yml`)
**Triggers:**
- When a GitHub Release is published
- Manual trigger with version input

**What it does:**
- ✅ Builds the library
- ✅ Packs with the release version
- ✅ Publishes to NuGet.org
- ✅ Uploads package as artifact

**Use for:** Official stable releases

### 3. Publish Pre-release (`publish-prerelease.yml`)
**Triggers:**
- Push to `dev`, `beta`, or `preview` branches
- Manual trigger with customizable suffix

**What it does:**
- ✅ Generates pre-release version (e.g., 1.0.0-beta.1)
- ✅ Builds and packs
- ✅ Publishes to NuGet.org as pre-release
- ✅ Auto-increments build number

**Use for:** Beta, alpha, RC, and preview versions

## 📦 Publishing Workflows

### Publishing a Stable Release

**Recommended Method: GitHub Release**

1. **Update version** in the project file:
   ```bash
   # Edit src/Brysageek.ApplicationInsights.Blazor.Wasm/Brysageek.ApplicationInsights.Blazor.Wasm.csproj
   # Change <Version>1.0.0</Version> to your new version
   ```

2. **Commit and push**:
   ```bash
   git add .
   git commit -m "Bump version to 1.1.0"
   git push
   ```

3. **Create a Git tag**:
   ```bash
   git tag -a v1.1.0 -m "Release version 1.1.0"
   git push --tags
   ```

4. **Create GitHub Release**:
   - Go to https://github.com/Brysageek/ApplicationInsightsBlazor/releases
   - Click "Draft a new release"
   - Choose tag: `v1.1.0`
   - Title: `v1.1.0`
   - Description: Add release notes
   - Click "Publish release"

5. **Automatic publish**: The workflow will automatically publish to NuGet!

**Alternative: Manual Trigger**

1. Go to Actions → "Publish to NuGet"
2. Click "Run workflow"
3. Enter version (e.g., `1.1.0`)
4. Click "Run workflow"

### Publishing a Pre-release Version

**Method 1: Automatic (Push to dev/beta/preview branch)**

```bash
# Switch to dev branch
git checkout dev

# Make your changes
git add .
git commit -m "New feature for testing"
git push

# Workflow automatically publishes as 1.0.0-beta.X
```

**Method 2: Manual with Custom Suffix**

1. Go to Actions → "Publish Pre-release"
2. Click "Run workflow"
3. Select pre-release suffix:
   - `beta` - For beta releases (e.g., 1.0.0-beta.1)
   - `alpha` - For alpha releases (e.g., 1.0.0-alpha.1)
   - `rc` - For release candidates (e.g., 1.0.0-rc.1)
   - `preview` - For preview releases (e.g., 1.0.0-preview.1)
4. Optionally specify build number (or leave blank for auto-increment)
5. Click "Run workflow"

## 📋 Version Number Conventions

### Stable Releases
- Format: `MAJOR.MINOR.PATCH` (e.g., `1.0.0`, `1.2.3`)
- Used for production-ready releases
- Follows Semantic Versioning (SemVer)

### Pre-release Versions
- Format: `MAJOR.MINOR.PATCH-SUFFIX.BUILD` (e.g., `1.0.0-beta.1`)
- Suffixes:
  - **alpha**: Very early testing, unstable
  - **beta**: Feature complete, but may have bugs
  - **rc**: Release candidate, nearly stable
  - **preview**: Preview of upcoming features

## 🔍 Viewing Published Packages

After publishing:
- **NuGet.org**: https://www.nuget.org/packages/Brysageek.ApplicationInsights.Blazor.Wasm
- **Package versions**: Check all versions including pre-releases
- **Download stats**: View on the NuGet page

## 🧪 Testing Pre-release Packages

Install a pre-release version in a test project:

```bash
# Install latest pre-release
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm --prerelease

# Install specific pre-release version
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm --version 1.0.0-beta.1
```

## 📊 Workflow Status Badges

Add these to your README.md to show build status:

```markdown
[![Build](https://github.com/Brysageek/ApplicationInsightsBlazor/actions/workflows/build.yml/badge.svg)](https://github.com/Brysageek/ApplicationInsightsBlazor/actions/workflows/build.yml)
[![Publish](https://github.com/Brysageek/ApplicationInsightsBlazor/actions/workflows/publish.yml/badge.svg)](https://github.com/Brysageek/ApplicationInsightsBlazor/actions/workflows/publish.yml)
[![NuGet](https://img.shields.io/nuget/v/Brysageek.ApplicationInsights.Blazor.Wasm.svg)](https://www.nuget.org/packages/Brysageek.ApplicationInsights.Blazor.Wasm/)
```

## 🔧 Troubleshooting

### "Authentication failed" Error
- Verify `NUGET_API_KEY` secret is set correctly in GitHub
- Check that API key has "Push" permissions
- Ensure API key hasn't expired

### "Package already exists" Error
- You're trying to publish a version that already exists
- Increment the version number
- NuGet versions are immutable once published

### Workflow Not Triggering
- Check branch names match trigger conditions
- Ensure you've pushed commits/tags
- Verify workflow files are in `.github/workflows/`

### Build Failures
- Check the Actions tab for detailed logs
- Ensure .NET version is compatible (10.0.x)
- Verify all dependencies can be restored

## 🎯 Best Practices

1. **Use dev branch** for pre-release testing
2. **Use Pull Requests** to merge dev → main (even solo!)
3. **Always test pre-releases** before stable release
4. **Update CHANGELOG.md** with each release
5. **Create GitHub Releases** for major versions
6. **Use semantic versioning** for version numbers
7. **Tag releases** in git for traceability
8. **Set up branch protection** on main (see BRANCH_PROTECTION_GUIDE.md)

## 🚀 Example Release Workflow (with PRs)

```bash
# 1. Work on new feature in feature branch
git checkout dev
git checkout -b feature/new-telemetry
# ... make changes ...
git commit -m "Add new telemetry feature"
git push origin feature/new-telemetry

# 2. Create PR to dev (feature → dev)
# Go to GitHub and create PR
# Review and merge

# 3. Pre-release auto-publishes when merged to dev
# → Automatically publishes 1.1.0-beta.X to NuGet

# 4. Test the beta in real projects
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm --prerelease

# 5. When ready, update version for release
git checkout dev
# Update version in .csproj to 1.1.0
# Update CHANGELOG.md
git add .
git commit -m "Bump version to 1.1.0"
git push

# 6. Create PR from dev to main
# Go to: https://github.com/brysageek/ApplicationInsightsBlazor/compare/main...dev
# Create PR with title "Release: v1.1.0"
# Review changes
# Merge PR

# 7. Tag and create GitHub Release
git checkout main
git pull
git tag -a v1.1.0 -m "Release 1.1.0"
git push --tags

# 8. Create GitHub Release
# → Automatically publishes 1.1.0 to NuGet
```

## 📞 Need Help?

- Check the [Actions tab](https://github.com/Brysageek/ApplicationInsightsBlazor/actions) for workflow runs
- Review workflow logs for detailed error messages
- Ensure all secrets are configured correctly

---

**Your CI/CD pipeline is now ready!** 🎉

Every commit to `dev` creates a pre-release, and every GitHub Release publishes to NuGet automatically!
