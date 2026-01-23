# Publishing to NuGet.org - Step by Step Guide

## Prerequisites

### 1. Create a NuGet.org Account
1. Go to https://www.nuget.org/
2. Click "Sign in" or "Register"
3. Create an account or sign in with Microsoft/GitHub

### 2. Generate an API Key
1. Sign in to NuGet.org
2. Click your username → "API Keys"
3. Click "Create" button
4. Configure your API key:
   - **Key Name**: "Brysageek.ApplicationInsights.Blazor.Wasm Upload"
   - **Package Owner**: Your username
   - **Glob Pattern**: "Brysageek.ApplicationInsights.Blazor.Wasm*"
   - **Select Scopes**: Check "Push new packages and package versions"
5. Click "Create"
6. **IMPORTANT**: Copy the API key - you won't see it again!

## Before Publishing

### Update Package Metadata

Edit `src/Brysageek.ApplicationInsights.Blazor.Wasm/Brysageek.ApplicationInsights.Blazor.Wasm.csproj`:

```xml
<PropertyGroup>
  <Authors>Your Name</Authors>
  <Company>Your Company</Company>
  <RepositoryUrl>https://github.com/Brysageek/ApplicationInsightsBlazor</RepositoryUrl>
</PropertyGroup>
```

## Publishing Commands

### Option 1: Using API Key Directly
```bash
dotnet nuget push packages/Brysageek.ApplicationInsights.Blazor.Wasm.1.0.0.nupkg --api-key YOUR_API_KEY --source https://api.nuget.org/v3/index.json
```

### Option 2: Store API Key (More Secure)
```bash
# Store the API key (do this once)
dotnet nuget setapikey YOUR_API_KEY --source https://api.nuget.org/v3/index.json

# Then publish (simpler command)
dotnet nuget push packages/Brysageek.ApplicationInsights.Blazor.Wasm.1.0.0.nupkg --source https://api.nuget.org/v3/index.json
```

## After Publishing

1. **Validation**: NuGet.org will validate your package (takes a few minutes)
2. **Package Page**: Your package will be available at: https://www.nuget.org/packages/Brysageek.ApplicationInsights.Blazor.Wasm/
3. **Indexing**: May take 15-30 minutes to appear in search results
4. **README**: Your README.md will display on the package page

## Testing Before Publishing

### Test Locally
```bash
# Install from local package
cd TestProject
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm --source C:\source\repos\ApplicationInsightsBlazor\packages
```

## Publishing Checklist

- [ ] Updated Author name in .csproj
- [ ] Updated Company name in .csproj
- [ ] Updated RepositoryUrl in .csproj (if you have a repo)
- [ ] Reviewed README.md
- [ ] Built and tested the package locally
- [ ] Created NuGet.org account
- [ ] Generated API key
- [ ] Ready to publish!

## Important Notes

⚠️ **Package names are permanent** - You cannot delete or reclaim a package ID after publishing
⚠️ **Versions are immutable** - You cannot change a version after it's published
⚠️ **Test thoroughly** - Make sure everything works before publishing
⚠️ **Security** - Never commit your API key to source control

## Troubleshooting

### "Package already exists"
- The package name is taken. Change the PackageId in .csproj

### "Authentication failed"
- Check your API key is correct
- Verify the API key has "Push" permissions

### "Validation failed"
- Review the validation errors on NuGet.org
- Fix issues and republish with a new version number

## Next Steps After Publishing

1. **Tag the release** in git:
   ```bash
   git tag v1.0.0
   git push --tags
   ```

2. **Create GitHub Release** (if using GitHub)

3. **Monitor downloads** on NuGet.org

4. **Respond to issues** from users

## Need Help?

If you provide me with:
1. Your Author/Company name
2. Your repository URL (optional)
3. Your NuGet API key

I can update the metadata and publish for you!
