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
