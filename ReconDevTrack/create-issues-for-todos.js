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
  const { data: issues } = await octokit.issues.listForRepo({
    owner,
    repo,
    state: 'open',
    labels: 'todo'
  })

  return issues.some(issue => issue.title === title)
}

async function createIssue (title, body) {
  // Check if an issue with the same title already exists
  const exists = await issueExists(title)
  if (!exists) {
    await octokit.issues.create({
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

function findTODOs (filePath) {
  const content = fs.readFileSync(filePath, 'utf8')
  const lines = content.split('\n')

  lines.forEach((line, index) => {
    if (line.includes('TODO')) {
      const todoText = line.split('TODO:')[1].trim()
      const title = `TODO: ${todoText}`
      const body = `Found a TODO comment in [${filePath}] at line ${index + 1}: ${todoText}`

      createIssue(title, body).catch(console.error)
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
