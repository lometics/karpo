# Releasing Karpo

For the maintainers.

A release is a tag on `master`, `v` and three numbers:

```powershell
git switch master; git pull
git tag v1.0.1
git push origin v1.0.1
```

The tag starts `.github\workflows\release.yml`, which

1. builds `Karpo.exe` for the Microsoft Store (native AOT) and runs its smoke check,
2. packs `Karpo_1.0.1_x64.msixupload` (`scripts\package.ps1`: the package, and the symbols with which
   Partner Center's Health page can name a crash's or a hang's places) and keeps it on the run (Actions › the run ›
   Artifacts) for a week,
3. hands the package to the Microsoft Store as an update and submits it for certification, where the
   repository is set up for that (below). Otherwise download the `.msixupload` from the run
   (`gh run download <run> -n Karpo_1.0.1_x64`), upload it in Partner Center › Karpo › Packages, and
   submit.

Nothing is signed by us: the Store signs what it publishes. And Karpo is published in the Microsoft
Store alone: a tag makes **no GitHub release**, and none is made by hand.

**Choosing the number.** The Store takes only a version higher than the one it has. Raise the third
number for fixes, the second for something new, the first for a new major version (Karpo Pro's
"free updates for this major version" is about that first number). Tag only a commit CI has passed.

**Trying the pipeline without releasing**: Actions › Release › Run workflow, with a version typed in.
The package is kept on the run and goes nowhere else.

**The same package on your own PC**: `./scripts/package.ps1 -Version 1.0.1` (it needs Visual Studio's
C++ build tools and the Windows SDK). To run it, with Developer Mode on:
`Add-AppxPackage -Register artifacts\package\layout\AppxManifest.xml`.

## Letting a tag submit to the Store

Set up once, by the owner of the Partner Center account. It works only after Karpo's first submission
has been made **and published** by hand in Partner Center: the Store's tools update an app that is
live, they don't create one.

1. Partner Center › ⚙ Account settings › Tenants: associate a Microsoft Entra ID tenant with the
   account (or create one there).
2. Account settings › User management › Microsoft Entra applications: add an application **from
   here** (one made in the Entra admin center is not authorized) and give it the **Manager** role.
   Note its tenant ID and client ID, and add a key: the client secret, shown once.
3. In this repository, Settings › Secrets and variables › Actions:
   - secrets `STORE_TENANT_ID`, `STORE_CLIENT_ID`, `STORE_CLIENT_SECRET`, and `STORE_SELLER_ID`: the
     number Partner Center calls Seller ID or Publisher ID (Account settings › Legal info, or
     Developer settings › Identifiers);
   - variable `STORE_SUBMIT` = `true`.

Until then, and whenever `STORE_SUBMIT` is not `true`, a tag stops at the package kept on its run.

What the `store` job does (`msstore publish <the .msixupload> --appId 9MXKV2VWR2CP --replacePackages`, the Microsoft Store
Developer CLI): it copies the last published submission, replaces its package with the tag's, commits
it for certification and ends when Partner Center has taken it. Certification goes on without it; its
result comes by email and stands in Partner Center. Things to know:

- **One submission at a time.** While one is in certification the job fails, and the tag's package
  waits on its run for a week: tag again with the next number once the Store is done, or upload that
  package by hand.
- **A draft left open in Partner Center is deleted** by the job. And a submission the job made should
  not be edited in Partner Center before it is certified: the Store's tools can't touch it afterwards.
- **Publishing follows the last submission's choice.** The first one says "don't publish until I
  select Publish now"; while that stands, every update waits for that button after certification.
  Change it in Partner Center (Submission options) once, to publish as soon as certification passes.
- The Store's tools update **free** apps only. Karpo is free; Karpo Pro is an add-on, which a tag does
  not touch.
- Whether a personal (individual) Partner Center account offers "Microsoft Entra applications" at all
  is not written down by Microsoft. Where it doesn't, the package from the run is uploaded by hand,
  which is one drag.

What a tag does **not** change: the Store listing's words and pictures (`store\README.md`), the price
and the age rating. Those are edited in Partner Center, and the next update carries them on.

## What the source does not hold

Nothing secret is committed, ever: the repository is public, and so is everything that was once in it.

Google's client secret is the one thing a full build needs from outside (`docs\widgets.md` §713). A
build without it works and simply offers no Google account, so a fork and CI need nothing. The
maintainers' PCs have it in `Local.Build.props` beside `Directory.Build.props`, a file `.gitignore`
keeps out:

```xml
<Project>
  <PropertyGroup>
    <KarpoGoogleClientSecret>…</KarpoGoogleClientSecret>
  </PropertyGroup>
</Project>
```

**The Store's Karpo has no Google sign-in for now** (`docs\widgets.md` §716): Google has not verified
Karpo, and until it has, only accounts named as test users could sign in. `scripts\package.ps1`
builds and packs it without (and refuses one that has it), and "Add a Google account" is not in its
menu. Once Google has verified Karpo:

- in this repository, Settings › Secrets and variables › Actions › Variables: `GOOGLE_SIGN_IN` =
  `true`. The release workflow then gives the build the repository's secret
  `KARPO_GOOGLE_CLIENT_SECRET` and packs with `-WithGoogle`;
- on your own PC: `./scripts/package.ps1 -Version 1.2.0 -WithGoogle`.
