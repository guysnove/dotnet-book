---
chapter: 30
---

# Quiz and summary for chapter 30

## Quiz

{{quiz}}

## What to remember

{{picture 30-203-0 | Summary. Plan first: a user story, testable criteria, design, a scope Data: entity, relationship, OnDelete, a migration you read Logic: test first; repositories that start from "mine"; Pages and API share one repository and one input class Integration tests found four real bugs; Small commits on a branch; review; merge with --no-ff; Upgrade: backup, new folder, migrate, check, rehearse the rollback}}

Let’s summarise the capstone. Plan first: a user story with a why, acceptance criteria you can test, a design for the data and the addresses, and a clear idea of what’s out of scope. The data: an entity, a relationship with the right on delete rule, and a migration you read before applying. The logic: test first, and repositories where every query starts from the user’s own data. Pages for people and an API for programs, sharing one repository and one input class. Integration tests, for every criterion except one. Together with the tests for the exercises, they found four real bugs: a limit hit by tests, a missing partial, broken links, and a shared rate limit. Small commits on a branch, a review, and a merge. And an upgrade: backup, a new release folder, the migration, checks, and a rehearsed way back.

### This chapter in real numbers

{{picture 30-204-0 | This chapter in real numbers. Commits on the branch; Files changed lines added; Tests before after; Real bugs found by tests; Accessibility violations (axe); Upgrade: migrations applied users signed out; 10; 24 files changed, 946 insertions(+), 7 deletions(-) 30 > 41; 4 (2 in views, 2 in rate limiting); on the task page and the list; 1/0}}

Here’s the chapter in real numbers, all from the runs you’ve seen. The branch: 10 commits. The size of the change, from git. Tests: 30 before, 41 after. Real bugs found by tests: four. Two in the views, and two in rate limiting, one of them in Chapter 27’s code. Accessibility violations found by axe: none. And the upgrade: one migration applied, and nobody signed out.

### Your method for any new feature

{{picture 30-205-0 | Your method for any new feature. 1. Story, criteria, scope; 2. Design: data, addresses, rules, a sketch; 3. A branch; small commits, bottom layer first; 4. for every criterion, including the unhappy paths; 5. A security review, a diff review; 6. Merge, then an upgrade with a backup and a way back}}

If you take one thing from this chapter, take this method. It works for a checklist, and it works for features a hundred times bigger. One: a user story with its why, testable acceptance criteria, and what’s out of scope. Two: a design. The data, the addresses, the rules, especially who may do what, and a sketch of the screens. Three: a branch, and small commits, from the data up. Four: a test for every criterion, including the error paths. Five: a security review, and a careful read of the whole diff. Six: merge, and deploy as an upgrade: backup, new folder, checks, and a rehearsed way back.

### Looking back honestly: what I’d do differently

{{picture 30-206-0 | Looking back honestly: what I’d do differently. Write the unhappy-path tests before the views; Check old code the feature leans on; Write criterion 3's test straight away; Comment the decisions as they're made}}

Finally, an honest retrospective: what I’d do differently next time. Every project deserves one, even a successful one. Write the unhappy-path tests before the views. Two of the four bugs were in an error path I hadn’t clicked. Check the old code the feature leans on. The rate limit had a bug for three chapters, and only a new kind of test showed it. Write criterion three’s test straight away, instead of leaving a gap. And comment decisions as they’re made, like the gaps in positions, rather than when a reviewer asks.

