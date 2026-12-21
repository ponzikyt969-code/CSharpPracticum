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
