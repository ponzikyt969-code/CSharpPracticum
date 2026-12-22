# Git notes

## Task 15 — Basic git
### Commands
```bash
git init -b main
git add -A && git commit -m "..."
git switch -c feature/git-basics
git commit -am "docs: task 15 - add run instructions"
git switch main
git merge --no-ff feature/git-basics
git switch -c feature/conflict-demo      # меняем 1-ю строку README.md
git switch main                          # меняем ту же строку
git merge feature/conflict-demo          # конфликт
# правим README.md, убираем маркеры
git add README.md && git commit
```
### Конфликт
```text
Auto-merging README.md
CONFLICT (content): Merge conflict in README.md
Automatic merge failed; fix conflicts and then commit the result.

<<<<<<< HEAD
# Практикум по C#: консольное приложение
=======
# CSharpPracticum: 50 заданий
>>>>>>> feature/conflict-demo
```
### Output (git log --graph --oneline --all)
```text
* ed95283 feat: task 14 - age calculator
* 63e766e feat: task 13 - word counter
* 79b23ff feat: task 12 - palindrome
* 7983087 feat: task 11 - matrix diagonal
* d2ec6ee feat: task 10 - sorting
* 70874e8 feat: task 09 - array stats
* a791c93 feat: task 08 - fizzbuzz
* 1493819 feat: task 07 - reverse string
* 27f4654 feat: task 06 - digit sum
* b167c66 feat: task 05 - multiplication table
* f62748c feat: task 04 - even or odd
* 5807498 feat: task 03 - calculator
* 46e1801 feat: task 02 - primitive types
* a77baca feat: task 01 - hello world
*   3323fb2 merge: task 15 - resolve README title conflict
|\  
| * 9373f0d docs: task 15 - rename title in branch
* | 1051a3b docs: task 15 - rename title in main
|/  
*   fcc8a66 Merge branch 'feature/git-basics'
|\  
| * 46c7de9 docs: task 15 - add run instructions
|/  
* bda32f8 docs: add readme
* a469698 chore: add project skeleton and console menu
* b05c2a5 chore: add gitignore and editorconfig
```
### What I learned
Конфликт возникает, когда две ветки меняют одну и ту же строку. Нужно выбрать итоговый текст, убрать маркеры, сделать git add и commit.

## Task 35 — Branches & PR
Коммит `chore: add gitignore and editorconfig` — первый в истории репозитория.
### PR link
(вставить ссылку после создания Pull Request из feature/task-35 в main)
### Rebase result
Ветка feature/rebase-demo, команда `git rebase -i HEAD~3` (squash).

До:
```text
165c8a7 docs: task 35 - rebase demo step 3
08039d5 docs: task 35 - rebase demo step 2
6d1bb6a docs: task 35 - rebase demo step 1
7db1dd0 Merge branch 'level-2'
dd6e92c feat: task 34 - linq word groups
```
После (git log --oneline):
```text
11f0f3e docs: task 35 - squash rebase demo
7db1dd0 Merge branch 'level-2'
dd6e92c feat: task 34 - linq word groups
5e2d1b3 feat: task 33 - linq employees
4f74345 feat: task 32 - temperature validation
```

## Task 46 — git stash
```text
$ git stash
Saved working directory and index state WIP on level-3: 5a586c7 feat: task 46 - git stash description

$ git stash list   # после stash
stash@{0}: WIP on level-3: 5a586c7 feat: task 46 - git stash description

$ git switch main && git switch level-3
$ git stash pop
On branch level-3
Changes not staged for commit:
  (use "git add <file>..." to update what will be committed)
  (use "git restore <file>..." to discard changes in working directory)
	modified:   README.md

no changes added to commit (use "git add" and/or "git commit -a")
Dropped refs/stash@{0} (2ba479508404be052769f46614b5495f8f436dd2)

$ git stash list   # после pop (пусто)
```

## Task 47 — git rebase -i
Команда: `git rebase -i HEAD~4`, у коммитов 2–4 `pick` заменён на `squash`.
### До
```text
9e19b1e docs: task 47 - small commit 4
25df8af docs: task 47 - small commit 3
996d029 docs: task 47 - small commit 2
f0eb695 docs: task 47 - small commit 1
607fd73 docs: task 46 - add stash notes
5a586c7 feat: task 46 - git stash description
```
### После
```text
867d572 docs: task 47 - squash four commits
607fd73 docs: task 46 - add stash notes
5a586c7 feat: task 46 - git stash description
ffe8739 feat: task 45 - library with unit tests
911a0d0 feat: task 44 - todo list
216fdcd feat: task 43 - catch order
```

## Task 48 — tags
```text
$ git tag -a v1.0.0 -m "Release v1.0.0"
$ git tag
v1.0.0

$ git show v1.0.0 --stat
tag v1.0.0
Tagger: Кирилл Усков <yskovkirill66@gmail.com>
Date:   Tue Dec 22 00:40:02 2026 +0300

Release v1.0.0

commit cc502a2d12d463fcee1a0cc0b74dead299f0eeb5
Merge: 749de27 88123d4
Author: Кирилл Усков <yskovkirill66@gmail.com>
Date:   Tue Dec 22 00:40:00 2026 +0300

    Merge branch 'level-3'

 CSharpPracticum.Tests/CSharpPracticum.Tests.csproj | 18 +++++
 CSharpPracticum.Tests/LibraryTests.cs              | 75 +++++++++++++++++++
 CSharpPracticum/Tasks/Level3/Library/Book.cs       | 16 +++++
 .../Tasks/Level3/Library/BookLibrary.cs            | 42 +++++++++++
 CSharpPracticum/Tasks/Level3/Library/Reader.cs     | 18 +++++
 CSharpPracticum/Tasks/Level3/Task36_Duplicates.cs  | 52 ++++++++++++++
 CSharpPracticum/Tasks/Level3/Task37_Fibonacci.cs   | 59 +++++++++++++++
 .../Tasks/Level3/Task38_ListBenchmark.cs           | 57 +++++++++++++++
 .../Tasks/Level3/Task39_EvenGenerator.cs           | 38 ++++++++++
 .../Tasks/Level3/Task40_AsyncDownload.cs           | 49 +++++++++++++
 CSharpPracticum/Tasks/Level3/Task41_WhenAll.cs     | 47 ++++++++++++
 .../Tasks/Level3/Task42_Cancellation.cs            | 46 ++++++++++++
 CSharpPracticum/Tasks/Level3/Task43_CatchOrder.cs  | 72 +++++++++++++++++++
 CSharpPracticum/Tasks/Level3/Task44_TodoApp.cs     | 84 ++++++++++++++++++++++
 CSharpPracticum/Tasks/Level3/Task45_LibraryDemo.cs | 47 ++++++++++++
 CSharpPracticum/Tasks/Level3/Task46_GitStash.cs    | 20 ++++++
 CSharpPracticum/Tasks/Level3/Task47_GitRebase.cs   | 20 ++++++
 CSharpPracticum/Tasks/Level3/TodoList/TaskItem.cs  | 14 ++++
 .../Tasks/Level3/TodoList/TaskRepository.cs        | 80 +++++++++++++++++++++
 .../Tasks/Level3/TodoList/TaskService.cs           | 29 ++++++++
 Practicum.sln                                      |  6 ++
 docs/squash-demo.md                                |  4 ++
 git-notes.md                                       | 43 +++++++++++
 23 files changed, 936 insertions(+)
```
Отправка тега: `git push origin v1.0.0`.

## Task 49 — reflog
```text
$ git log --oneline -3
d2cbac0 docs: task 49 - commit to be restored
c5e59c1 feat: task 49 - git reflog description
67c9915 docs: task 48 - add tag notes

$ git reset --hard HEAD~1
HEAD is now at c5e59c1 feat: task 49 - git reflog description

$ git log --oneline -3
c5e59c1 feat: task 49 - git reflog description
67c9915 docs: task 48 - add tag notes
cc502a2 Merge branch 'level-3'

$ git reflog -5
c5e59c1 HEAD@{0}: reset: moving to HEAD~1
d2cbac0 HEAD@{1}: commit: docs: task 49 - commit to be restored
c5e59c1 HEAD@{2}: commit: feat: task 49 - git reflog description
67c9915 HEAD@{3}: commit: docs: task 48 - add tag notes
cc502a2 HEAD@{4}: merge main: Fast-forward

$ git reset --hard d2cbac0
HEAD is now at d2cbac0 docs: task 49 - commit to be restored

$ git log --oneline -3
d2cbac0 docs: task 49 - commit to be restored
c5e59c1 feat: task 49 - git reflog description
67c9915 docs: task 48 - add tag notes

$ git reflog -6
d2cbac0 HEAD@{0}: reset: moving to d2cbac0
c5e59c1 HEAD@{1}: reset: moving to HEAD~1
d2cbac0 HEAD@{2}: commit: docs: task 49 - commit to be restored
c5e59c1 HEAD@{3}: commit: feat: task 49 - git reflog description
67c9915 HEAD@{4}: commit: docs: task 48 - add tag notes
cc502a2 HEAD@{5}: merge main: Fast-forward
```

## Task 50 — bisect
Коммит «refactor: task 50 - simplify loop» заменил `i <= n` на `i < n`.
```text
$ git bisect start
status: waiting for both good and bad commits
$ git bisect bad
status: waiting for good commit(s), bad commit known
$ git bisect good 6212557
Bisecting: 5 revisions left to test after this (roughly 3 steps)
[0a033a1ddd168b5d80276eb62fb71c229725a663] docs: task 50 - bisect demo step 5
# проверка через меню: SumUpTo(10) = 55
$ git bisect good
Bisecting: 2 revisions left to test after this (roughly 2 steps)
[2a08551cd9c2b45fd474f73c536bd1d93f51d443] docs: task 50 - bisect demo step 8
# проверка через меню: SumUpTo(10) = 45
$ git bisect bad
Bisecting: 0 revisions left to test after this (roughly 1 step)
[8439b433a3745d0333b9a24cc2f6231bb4e4ddc3] docs: task 50 - bisect demo step 7
# проверка через меню: SumUpTo(10) = 45
$ git bisect bad
Bisecting: 0 revisions left to test after this (roughly 0 steps)
[9fd563d8002c96473da467cb86ea135b7100d8d7] refactor: task 50 - simplify loop
# проверка через меню: SumUpTo(10) = 45
$ git bisect bad
9fd563d8002c96473da467cb86ea135b7100d8d7 is the first bad commit
commit 9fd563d8002c96473da467cb86ea135b7100d8d7
Author: Кирилл Усков <yskovkirill66@gmail.com>
Date:   Tue Dec 22 00:40:02 2026 +0300

    refactor: task 50 - simplify loop

 CSharpPracticum/Tasks/Level3/Task50_GitBisect.cs | 2 +-
 docs/bisect-demo.md                              | 1 +
 2 files changed, 2 insertions(+), 1 deletion(-)
$ git bisect reset
Previous HEAD position was 9fd563d refactor: task 50 - simplify loop
Switched to branch 'feature/bisect-demo'
```
