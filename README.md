# HoldTheLine

A World War strategy game developed in Unity.

## Table of Contents

- [Project Overview](#project-overview)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [Git Workflow](#git-workflow)
- [Branching Conventions](#branching-conventions)
- [Pull Request Policy](#pull-request-policy)
- [Code Review](#code-review)
- [Commit Conventions](#commit-conventions)
- [Unity Development Conventions](#unity-development-conventions)
- [Project Structure](#project-structure)
- [Team Rules](#team-rules)

---

## Project Overview

HoldTheLine is a World War strategy game developed using Unity.

The visual direction is inspired by Company of Heroes 2, focusing on a perspective top-down battlefield, tactical gameplay and detailed environments.

## Technology Stack

- **Game Engine:** Unity
- **Render Pipeline:** Universal Render Pipeline (URP)
- **Programming Language:** C#
- **Version Control:** Git
- **Remote Repository:** GitHub
- **Large File Storage:** Git LFS

All team members must use the same Unity Editor version.

---

## Getting Started

1. Clone the repository.
2. Check out the `development` branch.
3. Open the project using the correct Unity Editor version.
4. Allow Unity to import and generate project files.
5. Create a feature or bugfix branch before making changes.

Never commit Unity-generated cache files.

---

## Git Workflow

The project follows a branch-based workflow.

The main branches are:

| Branch        | Purpose                                        |
| ------------- | ---------------------------------------------- |
| `main`        | Stable releases                                |
| `development` | Integration of completed features and bugfixes |

All new work must originate from `development`.

Direct commits to `main` and `development` are not permitted.

### Standard workflow

1. Switch to `development`.
2. Pull the latest changes.
3. Create a new feature or bugfix branch from `development`.
4. Implement the changes.
5. Commit and push the branch.
6. Open a Pull Request targeting `development`.
7. Request a code review.
8. Resolve all review feedback.
9. Merge after approval.

---

## Branching Conventions

Branch names must follow these formats:

### Features

`feature/short-description`

Examples:

- `feature/unit-selection`
- `feature/camera-controller`
- `feature/tank-movement`
- `feature/battlefield-environment`

### Bug fixes

`bugfix/short-description`

Examples:

- `bugfix/unit-pathfinding`
- `bugfix/camera-zoom`
- `bugfix/null-reference-error`

### Branch rules

- All branches must be created from the latest `development` branch.
- Branch names must use lowercase letters.
- Words must be separated using hyphens (kebab-case).
- Branch names must be descriptive and concise.
- Do not use personal names in branch names.
- Do not commit directly to `main` or `development`.
- Every feature and bugfix branch must be submitted through a Pull Request.
- Delete merged branches after the Pull Request has been completed.

---

## Pull Request Policy

Every feature and bugfix branch requires a Pull Request.

### Target branches

| Source        | Target        |
| ------------- | ------------- |
| `feature/*`   | `development` |
| `bugfix/*`    | `development` |
| `development` | `main`        |

### Requirements

- Pull Requests must have a descriptive title.
- Explain what was changed and why.
- Reference related issues when applicable.
- Keep Pull Requests focused on one feature or bugfix.
- Avoid mixing unrelated changes.
- Resolve merge conflicts before merging.
- All required reviews must be completed before merging.

No direct pushes or merges to protected branches are allowed.

---

## Code Review

Code review is mandatory for every Pull Request.

### Review requirements

- At least one approval from another team member is required.
- The author cannot approve their own Pull Request.
- Reviewers must inspect the actual changes.
- Review comments must be addressed before merging.
- Requested changes must be resolved.
- All review conversations must be resolved before merging.

### Review checklist

- [ ] Code follows project conventions.
- [ ] No unrelated changes are included.
- [ ] No unnecessary files are committed.
- [ ] Unity references and asset metadata are preserved.
- [ ] No obvious errors or warnings are introduced.
- [ ] Changes have been tested in Unity.
- [ ] The Pull Request description explains the changes.

---

## Commit Conventions

Commit messages must be clear and descriptive.

Use the following prefixes:

| Prefix      | Purpose                       |
| ----------- | ----------------------------- |
| `feat:`     | New functionality             |
| `fix:`      | Bug fix                       |
| `refactor:` | Code restructuring            |
| `docs:`     | Documentation                 |
| `style:`    | Formatting or style changes   |
| `chore:`    | Maintenance and configuration |
| `test:`     | Tests                         |

Examples:

- `feat: add unit selection system`
- `feat: implement tank movement`
- `fix: resolve camera zoom issue`
- `refactor: simplify unit controller`
- `docs: update development conventions`

Commit messages must be written in English and describe the actual change.

---

## Unity Development Conventions

### General rules

- Always use the same Unity Editor version.
- Use Visible Meta Files.
- Use Force Text asset serialization.
- Never delete or ignore Unity `.meta` files.
- Never commit the `Library`, `Temp`, `Obj`, `Logs` or `UserSettings` directories.
- Do not commit generated IDE project files such as `.csproj` or `.sln`.
- Large binary assets must follow the configured Git LFS rules.

### Asset management

- Keep assets organized in the appropriate folders.
- Use descriptive names for scenes, prefabs, materials and scripts.
- Avoid duplicate assets.
- Never rename or move assets outside Unity without preserving their `.meta` files.
- Do not overwrite assets created or maintained by another team member without coordination.

### Scene management

- Avoid editing the same Unity scene simultaneously.
- Communicate before making significant changes to shared scenes.
- Prefer reusable prefabs for units, buildings and environment objects.
- Keep scenes focused on their intended purpose.

### C# conventions

- Use PascalCase for classes, methods, properties and public members.
- Use camelCase for local variables and private fields.
- Use meaningful and descriptive names.
- Keep classes focused on a single responsibility.
- Avoid unnecessary dependencies between systems.
- Remove unused code and debug statements before merging.

Example:

```csharp
public class UnitController : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f;

    public void MoveToPosition(Vector3 targetPosition)
    {
        // Movement implementation
    }
}
```

---

## Project Structure

The Unity project should follow this general structure:

```text
Assets/
├── Art/
│   ├── Characters/
│   ├── Vehicles/
│   ├── Buildings/
│   └── Environment/
│
├── Audio/
│
├── Materials/
│
├── Prefabs/
│   ├── Units/
│   ├── Vehicles/
│   └── Environment/
│
├── Scenes/
│
├── Scripts/
│   ├── AI/
│   ├── Camera/
│   ├── Combat/
│   ├── GameManagement/
│   ├── Units/
│   └── UI/
│
└── UI/
```

Additional folders may be introduced when needed, provided the overall structure remains consistent.

---

## Team Rules

1. Always pull the latest `development` branch before starting new work.
2. Never work directly on `main` or `development`.
3. Every task must have its own feature or bugfix branch.
4. Every branch must originate from `development`.
5. Every feature and bugfix requires a Pull Request.
6. Every Pull Request requires at least one approval from another team member.
7. Do not merge your own Pull Requests without the required approval.
8. Communicate before modifying shared scenes or assets.
9. Keep commits small and meaningful.
10. Keep the `main` branch stable and production-ready.

---

**These conventions apply to all contributors working on HoldTheLine.**
