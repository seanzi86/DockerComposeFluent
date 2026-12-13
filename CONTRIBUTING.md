# Contributing

Thanks for considering a contribution to DockerComposeFluent.

## Getting started

Requires the .NET SDK (`netstandard2.0;net10.0` are the library's target frameworks; the SDK itself just needs to support `net10.0`).

```bash
dotnet restore
dotnet build
dotnet test
```

## Workflow

- Branch off `main` using `Features/<ShortDescription>` naming (e.g. `Features/CoreModels`), open a pull request against `main`.
- `main` is protected: PRs require the CI check to pass before merging, and merges are squash-only.
- Keep PRs scoped to a single issue/concern where possible.
- Reference the issue you're addressing in the PR description (e.g. `Closes #12`).

## Coding standards

Enforced via `.editorconfig` and `EnforceCodeStyleInBuild` (violations fail the build):

- **Block-scoped namespaces** (`namespace X { ... }`), not file-scoped (`namespace X;`).
- **No `var`** — always use the explicit type.
- **Private fields use an underscore prefix** (`_camelCase`, e.g. `_services`), but **constants are PascalCase** whatever their accessibility (`OnFailurePolicy`), which is the .NET convention.
- **UK English** in identifiers, comments and docs (e.g. `Serialise`, `Normalise`), except where a third-party or compose-spec name dictates otherwise.
- **XML `<summary>` doc comments on every public type and member** — this is a public package, so these become the IntelliSense docs consumers see. Missing docs on public members fail the build (`CS1591`); internal types and members should be documented too, but that is checked in review.
- **Note the minimum Compose version** when a property needs something newer than Compose 2.0: add `<remarks>Requires Compose 2.35.0 or later.</remarks>` (exactly that wording) to the model property, its builder methods, and any type that only exists for that property. The compose-spec text carries no version badges, so `scripts/check-compose-versions.py` derives the first Compose release that accepts each key from the compose-go schema history and fails if a remark is missing or lower. A remark may be higher when a release note shows the feature arrived later.
- **Link each summary back to the relevant [compose-spec](https://github.com/compose-spec/compose-spec) section** via `<see href="..."/>`, pointing at `main` (the spec has no tagged releases). An established property's spec text is unlikely to change shape; if the spec does add something new, that's new scope for its own release anyway.

## API design conventions

This library follows a few consistent conventions across the whole fluent API — please follow them in new code rather than introducing a one-off shape:

1. **Every nested compose concept gets a `Definition` + `Builder` pair.** e.g. a new `HealthcheckDefinition` record should come with a `HealthcheckBuilder`, and the parent builder exposes both a raw-model overload and an `Action<HealthcheckBuilder>` overload. The one exception is `GpusDefinition`, which is built through `ServiceBuilder.WithAllGpus()` and `WithGpu(...)` because a builder would add nothing.
2. **Every property with multiple YAML shapes gets a matching overload set** on the same method name: a raw short-form value, a common-params overload for the typical case, and an `Action<XBuilder>` overload for full control. Lists follow one of two shapes depending on the items:
   - **Items with several shapes** (a short string, a long form, a builder lambda: ports, volumes, secrets, configs, networks, env files, includes) get a singular `WithX(...)` family for one item and a plural `WithXs(IEnumerable<...>)` for several.
   - **Plain strings** (dns, links, cap_add, tmpfs, constraints, aliases...) get a single method named after the YAML key, with both a one-item and an `IEnumerable<string>` overload: `WithDns("8.8.8.8")` and `WithDns(new[] { "8.8.8.8", "1.1.1.1" })`. There is no plural to get wrong, which matters for keys that already end in `s` (`dns`, `links`) or that are not nouns (`cap_add`, `tmpfs`).
   A test (`ListNamingConventionTests`) fails if a plain-string list is given a singular/plural pair; add to its allow-list only for items that really have several shapes.
3. **Models are immutable.** Records with init-only properties — fluent calls produce new values, not in-place mutation.
4. **Serialisation stays out of the models.** YAML conversion logic belongs in the `Serialisation/` layer (`IYamlTypeConverter` implementations), not as attributes or interfaces on the model types.

## Tests

- Add object-graph unit tests for new builder methods (asserting on the resulting model).
- Add or extend a golden-file scenario when changing what YAML gets emitted: add a static method marked `[Scenario]` to the `<Feature>Scenarios` class in `test/DockerComposeFluent.Tests.Unit/Golden/Scenarios` (create the class for a new feature; scenarios are discovered by reflection, so there is no list to update). The class name gives the feature folder and the method name the fixture, so `PortsScenarios.Forms` is `Golden/Fixtures/ports/forms.verified.yml`. Then run `dotnet test`. Golden files are managed by [Verify](https://github.com/VerifyTests/Verify): a new or changed scenario fails and writes a `<name>.received.yml` next to its `<name>.verified.yml` fixture in `Golden/Fixtures/<feature>`. Review the difference, then accept it by replacing the `.verified.yml` file with the `.received.yml` one (or run `dotnet tool install -g verify.tool` once, then `dotnet verify accept -y`), and review the diff before committing. `.received.yml` files are git-ignored.
- The README quick start is the `readme/quick-start` golden scenario: its code sits between the `README:begin` and `README:end` markers in `Golden/Scenarios/ReadmeScenarios.cs`, and its YAML is `Golden/Fixtures/readme/quick-start.verified.yml`. A test fails if `README.md` stops matching either, so change all three together. Update the short "What is supported" list in the README when a property is added.
- CI runs `docker compose config` over every fixture with a pinned Docker Compose version (see `.github/workflows/ci.yml`), so the YAML must be accepted by the real tool, not just match a file. A fixture that uses a property from a newer Compose than the pinned one will fail there.
- CI publishes test results as a check on the PR (pass/fail counts, and the name and stack trace of any failing test), via `dotnet test --logger trx` in `ci.yml` and a separate `test-report.yml` workflow that turns the uploaded `.trx` into that check. Two workflows because a PR from a fork runs CI with a read-only token, which can't create a check run itself; `test-report.yml` runs in the context of `main` instead, so it works for a fork PR too - but only once that workflow file has itself been merged to `main`.
- CI also collects code coverage (`dotnet test --collect:"XPlat Code Coverage"`, via `coverlet.collector`, already a test-project dependency). A PR gets a coverage summary comment (`irongut/CodeCoverageSummary`); a push to `main` uploads coverage to [Coveralls](https://coveralls.io/github/seanzi86/DockerComposeFluent) (no account setup or secret needed - it identifies the repo from the default token), which is what the README's coverage badge reads from.

## Public API compatibility

CI compares the public API with the latest release on nuget.org (using .NET package validation, through
`scripts/check-api-compatibility.sh`) and reports anything removed or changed. Adding members is always fine.

This is **blocking**: `ci.yml` and `release.yml` run the script with `--enforce`, so a removed or changed
public member fails the build, and a job summary lists what changed. Without `--enforce` the script only warns,
which is useful for trying a change out. You can run it yourself:

```bash
scripts/check-api-compatibility.sh            # warns about a break
scripts/check-api-compatibility.sh --enforce  # exit 1 on a break, as CI does
```

If nuget.org cannot be reached, it warns and carries on rather than failing.

### Intentional breaking changes

When a break is deliberate, record it so it stops being reported:

```bash
dotnet pack src/DockerComposeFluent/DockerComposeFluent.csproj -c Release \
  -p:PackageValidationBaselineVersion=<latest release> -p:Version=<latest release>-dev \
  -p:ApiCompatGenerateSuppressionFile=true
```

Commit the `CompatibilitySuppressions.xml` it writes next to the project, and say why in the PR. Once a
release ships the change the suppression is no longer needed; the check tolerates stale ones, so tidy the
file up when convenient. After 1.0 a breaking change needs a new major version, so mark a member
`[Obsolete]` for at least one release before removing it.

## Docker Compose releases

CI validates the golden fixtures with the Docker Compose version pinned in `ci.yml`. Dependabot cannot bump
that input, so the `compose-release-watch` workflow checks weekly and opens an issue (labelled
`compose-release`) when a newer Compose is out. The issue lists how to catch up: read the release notes,
bump the pin, and re-run the parity audit for new attributes. You can run the check yourself:

```bash
scripts/check-compose-release.sh --dry-run
```

## Documentation audit

`scripts/audit-docs.mjs` runs in CI and checks every XML doc comment: spec links and anchors resolve, UK
spellings, builder members document every parameter and return value, model properties name their
compose-spec key, and version remarks use the exact wording, name a real Compose release, and agree between a
definition and its builder. `scripts/check-compose-versions.py` (about a minute, it clones Compose and
compose-go) checks the remarks against Compose's history, in its own CI job. Both exit non-zero on a problem.

```bash
node scripts/audit-docs.mjs
python3 scripts/check-compose-versions.py
```

## Dependencies

- Dependabot opens a weekly pull request for NuGet packages and one for GitHub Actions (minor and patch updates grouped, major updates separate). They must pass CI like any other change.
- The build fails on any known vulnerability in a NuGet package, direct or transitive (`NuGetAudit` in `Directory.Build.props`, warnings NU1901 to NU1904 as errors). CI also runs weekly, so a newly published advisory fails the build even when no PR is open. Fix it by updating the package; if no fixed version exists, suppress that one advisory with `NuGetAuditSuppress` and a comment explaining why and when to revisit it.
- The Docker Compose version used to validate fixtures in `.github/workflows/ci.yml` is pinned and is not updated by Dependabot, so bump it by hand.

## Releasing

Releases are cut by pushing a tag, for example `git tag v0.1.0 && git push origin v0.1.0`. The release workflow then runs the tests, packs the library with the version taken from the tag (the csproj `Version` is only a local `0.0.0-dev` default), publishes the package and its symbols to nuget.org using Trusted Publishing, and creates a GitHub Release with generated notes and the packages attached. A tag containing a hyphen (`v0.2.0-beta.1`) is published as a prerelease. A release can also be published from the GitHub UI (Releases, then Draft a new release, with a new tag): that creates the tag and starts the same workflow, which then attaches the packages to the release you made instead of creating another. Pushing a tag needs no secrets, but the `release` environment and the nuget.org Trusted Publishing policy must exist.

## Documentation site

The docs site (`website/`) is a Docusaurus project, published at
[seanzi86.github.io/DockerComposeFluent](https://seanzi86.github.io/DockerComposeFluent/). See
[`website/README.md`](website/README.md) for local development. Two things are generated from source rather
than hand-written: the API reference under `docs/api-reference/` (entirely generated and git-ignored; run
`npm run docs:api` in `website/` after changing a doc comment) and the tables in `docs/supported-properties.md`
(committed, but only the tables between its markers are generated; run `npm run docs:supported` and commit the
result). CI regenerates both on any pull request that touches `website/`, the library's source, or a generator
script, failing on a broken internal link or a stale supported-properties table; only a push to `main` deploys
the site, via [`.github/workflows/docs.yml`](.github/workflows/docs.yml).

## Issues and roadmap

Work is tracked via GitHub Issues and Milestones, grouped by release. Check the [milestones](../../milestones) page for the current roadmap and what's in scope for the next release.
