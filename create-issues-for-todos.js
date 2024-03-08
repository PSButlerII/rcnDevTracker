const fs = require('fs')
const path = require('path')
const { Octokit } = require('@octokit/rest')

const octokit = new Octokit({
  auth: process.env.GITHUB_TOKEN
})

const repoDetails = process.env.GITHUB_REPOSITORY.split('/')

const owner = repoDetails[0]
const repo = repoDetails[1]

async function issueExists (title) {
  const { data: issues } = await octokit.request('GET /repos/{owner}/{repo}/issues', {
    owner: 'PSButlerII',
    repo: 'rcnDevTracker',
    state: 'open',
    labels: 'todo',
    headers: {
      'X-GitHub-Api-Version': '2022-11-28'
    }
  })

  return issues.some(issue => issue.title === title)
}

async function createIssue (title, body) {
  // Check if an issue with the same title already exists
  const exists = await issueExists(title)
  if (!exists) {
    await await octokit.request('POST /repos/{owner}/{repo}/issues', {
      owner,
      repo,
      title,
      body,
      labels: ['todo']
    })
    console.log(`Created issue: ${title}`)
  } else {
    console.log(`Issue already exists: ${title}`)
  }
}

function findTODOs(filePath) {
  const content = fs.readFileSync(filePath, 'utf8');
  const lines = content.split('\n');

  lines.forEach((line, index) => {
      // Use a regular expression to find 'TODO' more flexibly
      const match = line.match(/TODO:/i); // Case-insensitive match for 'TODO:'
      if (match) {
          // Ensure we actually have text after 'TODO:'
          const splitIndex = match.index + match[0].length;
          const todoText = line.substring(splitIndex).trim();
          if (todoText) { // Check that todoText is not empty
              const title = `TODO: ${todoText}`;
              const body = `Found a TODO comment in [${filePath}] at line ${index + 1}: ${todoText}`;

              createIssue(title, body).catch(console.error);
          }
      }
  })
}


function scanDirectory (directory) {
  fs.readdirSync(directory, { withFileTypes: true }).forEach(dirent => {
    const fullPath = path.join(directory, dirent.name)
    if (dirent.isDirectory()) {
      scanDirectory(fullPath)
    } else if (dirent.isFile() && dirent.name.endsWith('.js')) {
      findTODOs(fullPath)
    }
  })
}

scanDirectory(process.env.GITHUB_WORKSPACE)
