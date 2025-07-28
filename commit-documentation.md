# Commit and Pull Request Documentation

## Create branch

1. Pull current development branch (develop)
   ```
   git pull
   ```
2. Create a new branch
   ```
   git checkout -b tsubramaniyan/2124735-create-documentation-for-commit-messages-format
   ```
   The branch name format consist of three fragments:

- **`tsubramaniyan`** nickname of the developer responsible for the task. The nickname format consists of the first letter of the first name and the full last name
- **`2124735`** task number
- **`create-documentation-for-commit-messages-format`** a brief description of the branch. The description of a branch consist of an average of three to five words. Description can be copied from task description
  ![task ticket](src/assets/images/docs/task-format.png)

## Create commit

1. Single commit
   ```
   git commit -a -m "#2124735 FE. Create documentation for commit messages format, branch name, PBI's number inside commit, PR format"
   ```
   The commit message format consist of two fragments:

- **`#2124735`** task number with a hashtag in the prefix
- **`FE. Create documentation for commit messages format, branch name, PBI's number inside commit, PR format`** message copied from task description

2. Multiple commits
   ```
   git commit -a -m "#2124735 added commit description"
   git commit -a -m "#2124735 added PR description"
   git commit -a -m "#2124735 refactor"
   ```
   When a large task and its execution consist of some parts, then you can break it into several commits.
   Commit message consist of two fragments:

- **`#2124735`** task number with a hashtag in the prefix
- **`added commit description`** a brief description of the stage

3. Multiple commits with multiple tasks on the same branch
   ```
   git commit -a -m "#2124735 FE. Create documentation for commit messages format, branch name, PBI's number inside commit, PR format"
   git commit -a -m "#1111111 FE. Fix documentation for commit messages format"
   git commit -a -m "#2222222 FE. Update documentation for commit messages format"
   ```
   Several small tasks logically related to each other can be performed in one branch. The commit message is generated for each task individually. See above "1. Single commit"

## Create Pull Request (PR)

```
git push
```

After the task is completed, branch the local repository to the remote repository. After successfully submitting the branch, we start creating a pull request

1. Single task
   ![pr card](src/assets/images/docs/pr-desc-format.png)
   Before creating a pull request, a description will be automatically inserted from the commit message. This description needs to be copied and pasted into the title
   > The pull request description has a similar commit message format. See above "1. Single commit"
   > Also, the work item will be automatically linked to the pull request
   > ![pr card](src/assets/images/docs/link-work-items.png)
2. Multiple tasks
   If there are several tasks in the same branch, you need to list their commit messages in the description of the pull request
   ![pr card](src/assets/images/docs/pr-multy-desc-format.png)
   In this case, title is described by the first task. You also need to manually link the work items.

## Deleting branch

After the pull request has been approved, it needs to be completed. If there are no plans to continue using the branch, then it should be deleted. This can be done by clicking the corresponding checkbox in the flyout when completing
![pr card](src/assets/images/docs/complete-pr.png)
