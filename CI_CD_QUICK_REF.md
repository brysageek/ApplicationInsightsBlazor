# CI/CD Quick Reference

## 🔑 Initial Setup (One-time)

1. Get NuGet API Key: https://www.nuget.org/account/apikeys
2. Add to GitHub: Settings → Secrets → Actions → New secret
   - Name: `NUGET_API_KEY`
   - Value: Your API key

## 📦 Publishing Cheat Sheet

### Stable Release (Production)
```bash
# Update version in .csproj, then:
git add .
git commit -m "Release v1.1.0"
git tag -a v1.1.0 -m "Release 1.1.0"
git push && git push --tags

# Create GitHub Release → Auto-publishes to NuGet
```

### Pre-release (Beta Testing)
```bash
# Option 1: Push to develop
git checkout develop
git push
# → Auto-publishes as 1.0.0-beta.X

# Option 2: Manual
# Actions → "Publish Pre-release" → Run workflow
```

## 🔄 Workflow Triggers

| Workflow | Trigger | Version | Purpose |
|----------|---------|---------|---------|
| **Build** | Push to main/develop | - | CI validation |
| **Publish** | GitHub Release | Stable (1.0.0) | Production release |
| **Pre-release** | Push to develop/beta | Pre-release (1.0.0-beta.1) | Testing |

## 🧪 Testing Pre-releases

```bash
# Install latest pre-release
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm --prerelease

# Install specific version
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm --version 1.0.0-beta.1
```

## 📊 Status Badges

Add to README.md:
```markdown
[![Build](https://github.com/Brysageek/ApplicationInsightsBlazor/actions/workflows/build.yml/badge.svg)](https://github.com/Brysageek/ApplicationInsightsBlazor/actions/workflows/build.yml)
[![NuGet](https://img.shields.io/nuget/v/Brysageek.ApplicationInsights.Blazor.Wasm.svg)](https://www.nuget.org/packages/Brysageek.ApplicationInsights.Blazor.Wasm/)
```

## 🎯 Version Formats

- **Stable**: `1.0.0`, `1.2.3`
- **Beta**: `1.0.0-beta.1`
- **Alpha**: `1.0.0-alpha.1`
- **RC**: `1.0.0-rc.1`
- **Preview**: `1.0.0-preview.1`

## ⚡ Quick Commands

```bash
# Check workflow status
gh run list

# View latest workflow run
gh run view

# Trigger manual publish
gh workflow run publish.yml -f version=1.1.0

# Trigger pre-release
gh workflow run publish-prerelease.yml
```

## 📖 Full Documentation

See **CI_CD_GUIDE.md** for complete details!
