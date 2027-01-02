# Commit Message Convention

- [Part 1](#part-1-general-rules) holds the general rules. They follow
  [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/) and common Git practice, and can be
  reused in any repository.
- [Part 2](#part-2-rules-of-this-repository) holds the rules that only apply to this repository.

# Part 1: General rules

## 1. Format

```
<type>(<scope>)<!>: <subject>

<body>          # optional

<footer>        # optional
```

- `<type>`: required, one of the types in the table below.
- `(<scope>)`: optional, the area or module touched. See [Scope](#3-scope).
- `<!>`: optional `!` right before the colon to flag a breaking change. See [Breaking changes](#6-breaking-changes).
- `<subject>`: required. See [Subject](#4-subject).

Leave a blank line between the subject, the body and the footer.

## 2. Types

| Type       | Use for                                                    |
|------------|------------------------------------------------------------|
| `feat`     | A new feature or public API addition                       |
| `fix`      | A bug fix                                                  |
| `perf`     | A performance improvement (no behavior change)             |
| `refactor` | A code change that neither fixes a bug nor adds a feature  |
| `docs`     | Documentation only, including doc comments in code         |
| `test`     | Adding or fixing tests                                     |
| `build`    | Build system, packaging, dependencies                      |
| `ci`       | CI workflows                                               |
| `style`    | Formatting or whitespace only, no change of code meaning   |
| `revert`   | Reverting a previous commit                                |
| `chore`    | Maintenance that doesn't fit the above                     |

The specification itself only defines `feat` and `fix`. The others are the default set of
[commitlint](https://commitlint.js.org), which comes from the Angular convention.

## 3. Scope

Optional but recommended: it tells the reader which area changed. Use a short, lowercase noun, and reuse
existing scopes instead of inventing a new name for the same area.

## 4. Subject

- **Imperative mood**: "add", "fix", "route", not "added" or "adds".
- Concise (aim for a first line of at most 72 characters), no trailing period.
- Describe *what* changed; put the *why* in the body if needed.

## 5. Footer

One `Token: value` (or `Token #value`) per line, after a blank line. Common ones:

| Footer                                | Use for                                                      |
|---------------------------------------|--------------------------------------------------------------|
| `Closes #123`                         | Close the issue when the commit reaches the default branch   |
| `Refs: #123`                          | Mention a related issue or commit without closing it         |
| `Co-authored-by: Name <email>`        | Credit another author                                        |
| `BREAKING CHANGE: <what to change>`   | Describe a breaking change                                   |

## 6. Breaking changes

A change is breaking when code that uses the public API has to be changed after the upgrade. **The type does not
matter**: renaming a public method is a `refactor`, and it is breaking.

Mark it in either way, or both:

- Add `!` before the colon: `feat(api)!: rename FilterGraph to Filtergraph`
- Add a footer:
  ```
  feat(api): rename FilterGraph to Filtergraph

  BREAKING CHANGE: FilterGraph is now Filtergraph; update all call sites.
  ```

## 7. Relation to Semantic Versioning

The commits since the last release tell which part of the version to raise
([SemVer](https://semver.org) `MAJOR.MINOR.PATCH`). The highest one wins:

| Commit                     | Raises  |
|----------------------------|---------|
| Any type with a breaking change | `MAJOR` |
| `feat`                     | `MINOR` |
| `fix`                      | `PATCH` |

The specification gives the other types no effect on the version unless they are breaking.

## 8. Examples

Good:

```text
feat(codec): add audio encoder wrappers (aac, libmp3lame, ac3, flac)
fix(culture): format numeric options with InvariantCulture
docs: mark demuxer/muxer consolidation as done
ci: add GitHub Actions workflow for the no-ffmpeg unit tests
```

Good, breaking:

```text
feat(api)!: rename FilterGraph to Filtergraph
refactor(demuxers)!: rename *Demuxer extension methods to *Demux
```

Good, with a body and a footer:

```text
fix(culture): format numeric options with InvariantCulture

Cultures with a decimal comma produced arguments that ffmpeg cannot parse.

Closes #123
```

Bad:

```text
update stuff                 # no type
Fixed the bug.               # no type, past tense, trailing period
```

# Part 2: Rules of this repository

## 9. Language: English only (mandatory)

**Every commit message MUST be written in English**: subject, body and footer. The package is public and the
changelog is English, so mixed-language history is rejected in review.

> ❌ `fix: sửa lỗi định dạng số theo culture`
> ✅ `fix(culture): format numeric options with InvariantCulture`

## 10. Scopes in use

Examples already used in this repo: `culture`, `muxers`, `demuxers`, `ffplay`, `codec`,
`subtitle`, `options`, `input`, `execute`, `autogen`, `symbol`, `roadmap`.

## 11. Changelog

[`CHANGELOG.md`](../CHANGELOG.md) is generated from commit messages by [git-cliff](https://git-cliff.org). Write each
subject as the line you want to read there; the first letter is capitalized automatically.

- There is one section per release tag **`vMAJOR.MINOR.PATCH`** (see "Release" in [README.MD](../README.MD)), e.g.
  `## [3.0.0]`. Commits without a tag yet are under `[Unreleased]`.
- Inside a section, commits are a **timeline**: newest on top, oldest at the bottom.
- The type is printed inline, e.g. `- *(feat)* **(muxers)** Add MovMuxer ...`, and breaking changes are tagged
  `[breaking]`.

What happens to each kind of message:

| Message                                                        | In changelog       |
|----------------------------------------------------------------|--------------------|
| A type of the [table above](#2-types)                          | Under its own type |
| Valid format, but another type (`foo: ...`)                    | `(other)`          |
| No `type:` prefix (merge commits, raw one-line messages)       | Dropped silently   |
| `chore(release): ...`, for release and version-bump bookkeeping | Skipped on purpose |
| `chore(deps): ...`, for dependency bumps                       | Skipped on purpose |

To regenerate it:

```powershell
.\Changelog.ps1              # rebuild CHANGELOG.md (releases after 2.1.0), add -Tag v3.0.0 to name the next one
.\Changelog.ps1 -Unreleased  # preview only the commits since the last tag
```

See [`cliff.toml`](../cliff.toml) for the exact parsing rules.
