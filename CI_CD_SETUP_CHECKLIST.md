# 🚀 CI/CD Setup Checklist

## ✅ Completed
- [x] GitHub Actions workflows created
- [x] Build workflow configured
- [x] Publish workflow configured
- [x] Pre-release workflow configured
- [x] Documentation created
- [x] README updated with badges
- [x] All committed to git

## 📋 Next Steps - In Order

### 1. Push to GitHub (If not done already)
```bash
git push origin main
```

### 2. Add NuGet API Key to GitHub Secrets

**This is REQUIRED before any publishing will work!**

1. **Get your NuGet API Key**:
   - Go to https://www.nuget.org/account/apikeys
   - Click "Create"
   - **Key Name**: `Brysageek.ApplicationInsights.Blazor.Wasm CI/CD`
   - **Expiration**: Choose duration (recommend 365 days)
   - **Select Scopes**: 
     - ✅ Push
     - ✅ Push new packages and package versions
   - **Glob Pattern**: `Brysageek.ApplicationInsights.Blazor.Wasm*`
   - Click "Create"
   - **⚠️ COPY THE KEY NOW** - You won't see it again!

2. **Add to GitHub Secrets**:
   - Go to: https://github.com/Brysageek/ApplicationInsightsBlazor/settings/secrets/actions
   - Click "New repository secret"
   - **Name**: `NUGET_API_KEY` (EXACTLY this name!)
   - **Secret**: Paste your API key
   - Click "Add secret"

### 3. Test the Build Workflow

The build workflow should have already run when you pushed. Check it:
- Go to: https://github.com/Brysageek/ApplicationInsightsBlazor/actions
- Look for the "Build and Test" workflow
- It should show a green checkmark ✅

If it failed, click it to see the error logs.

### 4. Optional: Create a Develop Branch for Pre-releases

```bash
# Create and push develop branch
git checkout -b develop
git push -u origin develop

# Switch back to main
git checkout main
```

Now pushes to `develop` will automatically create pre-release versions!

## 🎯 Publishing Options

### Option A: Manual NuGet Push (One Time)

For your first v1.0.0 release, you can manually push:

```bash
cd packages
dotnet nuget push Brysageek.ApplicationInsights.Blazor.Wasm.1.0.0.nupkg --api-key YOUR_KEY --source https://api.nuget.org/v3/index.json
```

Then future releases will be automated!

### Option B: Automated via GitHub Release

1. **Make sure NuGet API Key secret is set** (Step 2 above)
2. **Tag your current version**:
   ```bash
   git tag -a v1.0.0 -m "Initial release v1.0.0"
   git push --tags
   ```
3. **Create GitHub Release**:
   - Go to: https://github.com/Brysageek/ApplicationInsightsBlazor/releases/new
   - Choose tag: `v1.0.0`
   - Release title: `v1.0.0 - Initial Release`
   - Description: (Add release notes)
   - Click "Publish release"
4. **Watch the workflow**:
   - Go to Actions tab
   - "Publish to NuGet" workflow will run automatically
   - It will publish to NuGet.org!

### Option C: Test with Pre-release First

1. **Push to develop branch**:
   ```bash
   git checkout develop
   git push
   ```
2. **Workflow automatically creates**: `1.0.0-beta.1`
3. **Test the pre-release** in a project
4. **When ready, create release** on main (Option B)

## 🔍 Verifying Success

### After Publishing to NuGet:

1. **Check NuGet.org**:
   - Go to: https://www.nuget.org/packages/Brysageek.ApplicationInsights.Blazor.Wasm
   - Should see your package version
   - May take 5-15 minutes to appear

2. **Test Installation**:
   ```bash
   dotnet new console -n TestProject
   cd TestProject
   dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm
   # Should successfully install!
   ```

3. **Check Badges on GitHub**:
   - NuGet badge should show correct version
   - Build badge should be green ✅

## 🐛 Troubleshooting

### Workflow fails with "Authentication failed"
- ❌ NuGet API Key not set as GitHub secret
- ❌ Secret name is wrong (must be exactly `NUGET_API_KEY`)
- ❌ API key expired or has wrong permissions
- ✅ Double-check Step 2 above

### "Package already exists"
- Version already published to NuGet
- Need to increment version number in `.csproj`

### Build workflow fails
- Check the Actions tab for detailed logs
- Usually dependency or .NET version issues

### Pre-release not publishing
- Verify you're pushing to `develop` or `beta` branch
- Check that NuGet API Key secret is set

## 📊 Monitoring Your Workflows

**Actions Tab**: https://github.com/Brysageek/ApplicationInsightsBlazor/actions

You can:
- See all workflow runs
- View logs and debug failures
- Re-run failed workflows
- Manually trigger workflows

## ✨ You're All Set!

Once you complete Step 2 (NuGet API Key), your automated CI/CD pipeline is fully operational!

**Future workflow:**
1. Make changes on `develop` → Auto-publishes pre-release
2. Test the pre-release version
3. Merge to `main` and create GitHub Release → Auto-publishes stable version
4. Done! 🎉

---

**Questions?** See [CI_CD_GUIDE.md](CI_CD_GUIDE.md) for detailed documentation.
