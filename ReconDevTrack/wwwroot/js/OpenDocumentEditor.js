/*  Initialize editors */
/* region Quill Document Editor */
///
class Counter {
  constructor (quill, options) {
    this.quill = quill
    this.options = options
    this.container = document.querySelector(options.container)
    quill.on('text-change', this.update.bind(this))
    this.update() // Account for initial contents
  }

  calculate () {
    let text = this.quill.getText()
    if (this.options.unit === 'word') {
      text = text.trim()
      // Splitting empty text returns a non-empty array
      return text.length > 0 ? text.split(/\s+/).length : 0
    } else {
      return text.length
    }
  }

  update () {
    const length = this.calculate()
    let label = this.options.unit
    if (length !== 1) {
      label += 's'
    }
    this.container.innerText = length + ' ' + label
  }
}
Quill.register('modules/counter', Counter)
const options = {
  debug: 'info',
  modules: {
    counter: {
      container: '#counter',
      unit: 'word'
    },
    toolbar: [
      ['bold', 'italic', 'underline'],
      ['link', 'blockquote', 'code-block', 'image'],
      [{ list: 'ordered' }, { list: 'bullet' }],
      [{ header: [1, 2, 3, 4, 5, 6, false] }],
      [{ color: [] }, { background: [] }],
      [{ align: [] }],
      ['clean']
    ] // Selector for toolbar container

  },
  placeholder: 'Compose an epic...',
  readOnly: false,
  theme: 'snow'
}

const Inline = Quill.import('blots/inline')
const Block = Quill.import('blots/block')
const BlockEmbed = Quill.import('blots/block/embed')

class BoldBlot extends Inline { }
BoldBlot.blotName = 'bold'
BoldBlot.tagName = 'strong'

class ItalicBlot extends Inline { }
ItalicBlot.blotName = 'italic'
ItalicBlot.tagName = 'em'

class LinkBlot extends Inline {
  static create (url) {
    const node = super.create()
    node.setAttribute('href', url)
    node.setAttribute('target', '_blank')
    return node
  }

  static formats (node) {
    return node.getAttribute('href')
  }
}
LinkBlot.blotName = 'link'
LinkBlot.tagName = 'a'

class BlockquoteBlot extends Block { }
BlockquoteBlot.blotName = 'blockquote'
BlockquoteBlot.tagName = 'blockquote'

class HeaderBlot extends Block {
  static formats (node) {
    return HeaderBlot.tagName.indexOf(node.tagName) + 1
  }
}
HeaderBlot.blotName = 'header'
HeaderBlot.tagName = ['H1', 'H2']

class DividerBlot extends BlockEmbed { }
DividerBlot.blotName = 'divider'
DividerBlot.tagName = 'hr'

class ImageBlot extends BlockEmbed {
  static create (value) {
    const node = super.create()
    node.setAttribute('alt', value.alt)
    node.setAttribute('src', value.url)
    return node
  }

  static value (node) {
    return {
      alt: node.getAttribute('alt'),
      url: node.getAttribute('src')
    }
  }
}
ImageBlot.blotName = 'image'
ImageBlot.tagName = 'img'

class VideoBlot extends BlockEmbed {
  static create (url) {
    const node = super.create()
    node.setAttribute('src', url)
    node.setAttribute('frameborder', '0')
    node.setAttribute('allowfullscreen', true)
    return node
  }

  static formats (node) {
    const format = {}
    if (node.hasAttribute('height')) {
      format.height = node.getAttribute('height')
    }
    if (node.hasAttribute('width')) {
      format.width = node.getAttribute('width')
    }
    return format
  }

  static value (node) {
    return node.getAttribute('src')
  }

  format (name, value) {
    if (name === 'height' || name === 'width') {
      if (value) {
        this.domNode.setAttribute(name, value)
      } else {
        this.domNode.removeAttribute(name, value)
      }
    } else {
      super.format(name, value)
    }
  }
}
VideoBlot.blotName = 'video'
VideoBlot.tagName = 'iframe'

class TweetBlot extends BlockEmbed {
  static create (id) {
    const node = super.create()
    node.dataset.id = id
    twttr.widgets.createTweet(id, node)
    return node
  }

  static value (domNode) {
    return domNode.dataset.id
  }
}
TweetBlot.blotName = 'tweet'
TweetBlot.tagName = 'div'
TweetBlot.className = 'tweet'

Quill.register(BoldBlot)
Quill.register(ItalicBlot)
Quill.register(LinkBlot)
Quill.register(BlockquoteBlot)
Quill.register(HeaderBlot)
Quill.register(DividerBlot)
Quill.register(ImageBlot)
Quill.register(TweetBlot)
Quill.register(VideoBlot)

const quill = new Quill('#quill-editor', options)

quill.addContainer($('#tooltip-controls').get(0))
quill.addContainer($('#sidebar-controls').get(0))
quill.on(Quill.events.EDITOR_CHANGE, function (eventType, range) {
  if (eventType !== Quill.events.SELECTION_CHANGE) return
  if (range == null) return
  if (range.length === 0) {
    $('#tooltip-controls').hide()
    const [block, offset] = quill.scroll.descendant(Block, range.index)
    if (block != null && block.domNode.firstChild instanceof HTMLBRElement) {
      const lineBounds = quill.getBounds(range)
      $('#sidebar-controls').removeClass('active').show().css({
        left: lineBounds.left - 50,
        top: lineBounds.top - 2
      })
    } else {
      $('#tooltip-controls, #sidebar-controls').hide()
      $('#sidebar-controls').removeClass('active')
    }
  } else {
    $('#sidebar-controls, #sidebar-controls').hide()
    $('#sidebar-controls').removeClass('active')
    const rangeBounds = quill.getBounds(range)
    $('#tooltip-controls').show().css({
      left: rangeBounds.left + rangeBounds.width / 2 - $('#tooltip-controls').outerWidth() / 2,
      top: rangeBounds.bottom + 10
    })
  }
})

$('#bold-button').click(function () {
  quill.format('bold', true)
})

$('#italic-button').click(function () {
  const active = $(this).hasClass('active')
  quill.format('italic', true)
})

$('#link-button').click(function () {
  const value = prompt('Enter link URL')
  quill.format('link', value)
})

$('#blockquote-button').click(function () {
  console.log('blockquote')
  quill.format('blockquote', true)
})

$('#header-1-button').click(function () {
  quill.format('header', 1)
})

$('#header-2-button').click(function () {
  quill.format('header', 2)
})

$('#divider-button').click(function () {
  const range = quill.getSelection(true)
  quill.insertEmbed(range.index, 'divider', true, Quill.sources.USER)
  quill.setSelection(range.index + 1, Quill.sources.SILENT)
  $('#sidebar-controls').hide()
})

$('#image-button').click(function () {
  const range = quill.getSelection(true)
  quill.insertEmbed(range.index, 'image', {
    alt: 'Quill Cloud',
    url: 'https://quilljs.com/0.20/assets/images/cloud.png'
  }, Quill.sources.USER)
  quill.setSelection(range.index + 1, Quill.sources.SILENT)
  $('#sidebar-controls').hide()
})

$('#video-button').click(function () {
  const range = quill.getSelection(true)
  const url = 'https://www.youtube.com/embed/QHH3iSeDBLo?showinfo=0'
  quill.insertEmbed(range.index, 'video', url, Quill.sources.USER)
  quill.formatText(range.index + 1, 1, { height: '170', width: '400' })
  quill.setSelection(range.index + 1, Quill.sources.SILENT)
  $('#sidebar-controls').hide()
})

$('#tweet-button').click(function () {
  const range = quill.getSelection(true)
  const id = '464454167226904576'
  quill.insertEmbed(range.index, 'tweet', id, Quill.sources.USER)
  quill.setSelection(range.index + 1, Quill.sources.SILENT)
  $('#sidebar-controls').hide()
})

$('#show-controls').click(function () {
  $('#sidebar-controls').toggleClass('active')
  quill.focus()
})

const imageEditor = new fabric.Canvas('image-editor-canvas')
let codeEditor
/// /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// /////////////////////////////////////CODE EDITOR//////////////////////////////////////////////////////////////////////
require.config({ paths: { vs: '/dist/vs' } })

require(['vs/editor/editor.main'], function () {
  monaco.editor.create(document.getElementById('code-editor-container'), {
    value: 'console.log("Hello, world!")',
    language: 'javascript',
    theme: 'vs-dark',
    lineNumbers: 'on',
    roundedSelection: false,
    scrollBeyondLastLine: false,
    readOnly: false,
    fontSize: 16,
    fontFamily: 'Fira Code'
  })
  monaco.languages.registerCompletionItemProvider('javascript', {
    provideCompletionItems: function (model, position) {
      return {
        suggestions: [{
          label: 'console',
          kind: monaco.languages.CompletionItemKind.Function,
          insertText: 'console',
          detail: 'Log to console',
          documentation: 'Log output to console'
        }]
      }
    }
  })
  // To get the current value of the editor
  console.log(codeEditor.getValue())

  // To set a new value for the editor
  codeEditor.setValue('console.log("New value set!");')
})

/// /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
let selectedProjectId
let selectedFileName

const fetchFileContent = (fileUrl) => {
  fetch(fileUrl)
    .then(response => {
      if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`)
      console.log(`Response was ok: ${response.status}`)
      return response.blob() // Read the response as a Blob object
    })
    .then(blob => {
      console.log('Blob:', blob)
      const url = URL.createObjectURL(blob)
      console.log(url)

      handleFileContent(url, selectedFileName, blob)
      selectedFileName = null
      selectedProjectId = null
    })
    .catch(e => console.error('There was an error when fetching file content', e))
}
const handleFileContent = (fileUrl, fileName, fileData) => {
  const fileExtension = fileName.split('.').pop().toLowerCase()

  const imageType = getImageType(fileExtension)
  const documentType = getDocumentType(fileExtension)
  const codeType = getScriptType(fileExtension)

  if (documentType) {
    console.log(`Document file type:${documentType}`)
    document.querySelector('#document-editor-tab').click()
    readBlobAsText(fileData)
      .then(text => {
        console.log(`File content: ${text}`)
        quill.setContents([]) // clear the contents
        quill.clipboard.dangerouslyPasteHTML(text)
      })
      .catch(error => {
        console.error('Error reading blob as text: ', error)
      })
  } else if (imageType) {
    document.querySelector('#image-editor-tab').click()
    const img = new Image()
    img.src = URL.createObjectURL(fileData)
    img.onload = function () {
      // create a fabric.Image instance
      const fabricImg = new fabric.Image(img, {
        left: 10,
        top: 10,
        angle: 0,
        opacity: 1,
        width: 200,
        height: 200
      })
      imageEditor.add(fabricImg)
      imageEditor.renderAll()
    }
  } else if (codeType) {
    console.log(`Code file type:${codeType}`)
    document.querySelector('#code-editor-tab').click()
    if (codeEditor) {
      readBlobAsText(fileData)
        .then(text => {
          console.log(`File content: ${text}`)
          if (codeEditor.value != null) { codeEditor.setValue(null) }
          codeEditor.setValue(text)
        })
        .catch(error => {
          console.error('Error reading blob as text: ', error)
        })
    }
  }
}
function readBlobAsText (blob) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader()
    reader.onloadend = () => resolve(reader.result)
    reader.onerror = reject
    reader.readAsText(blob)
  })
};
document.querySelectorAll('.file-row').forEach(fileItem => {
  fileItem.addEventListener('click', function () {
    console.log(`Click event triggered for file: ${this.dataset.filename}`)
    selectedFileName = this.dataset.filename
    selectedProjectId = this.dataset.projectid
    console.log(`Selected file: ${selectedFileName} in project: ${selectedProjectId}`)
    const fileUrl = '/api/file/' + encodeURIComponent(selectedProjectId) + '/' + encodeURIComponent(selectedFileName)

    fetchFileContent(fileUrl)
  })
})
const saveFileContent = (saveUrl, data) => {
  fetch(saveUrl, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data)
  })
    .then(response => {
      if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`)
      return response.json()
    })
    .then(data => console.log('File saved successfully', data))
    .catch(e => console.error('There was an error when saving the file', e))
}
function getImageType (fileExtension) {
  const imageTypes = {
    jpg: 'jpeg',
    jpeg: 'jpeg',
    png: 'png',
    gif: 'gif',
    webp: 'webp',
    svg: 'svg+xml',
    bmp: 'bmp',
    tiff: 'tiff',
    ico: 'x-icon',
    jng: 'x-jng',
    cur: 'x-icon',
    tif: 'tiff',
    jfif: 'jpeg',
    pjpeg: 'jpeg',
    pjp: 'jpeg'

  }

  return imageTypes[fileExtension]
}
function getDocumentType (fileExtension) {
  const documentTypes = {
    pdf: 'pdf',
    doc: 'msword',
    docx: 'vnd.openxmlformats-officedocument.wordprocessingml.document',
    ppt: 'vnd.ms-powerpoint',
    pptx: 'vnd.openxmlformats-officedocument.presentationml.presentation',
    xls: 'vnd.ms-excel',
    xlsx: 'vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    csv: 'csv',
    txt: 'txt',
    rtf: 'rtf',
    xml: 'xml',
    md: 'markdown',
    yml: 'yaml',
    yaml: 'yaml',
    zip: 'zip',
    tar: 'tar',
    gz: 'gzip',
    rar: 'rar',
    json: 'json',
    html: 'html'

  }

  return documentTypes[fileExtension]
}
function getScriptType (fileExtension) {
  const scriptTypes = {
    js: 'javascript',
    ts: 'typescript',
    py: 'python',
    rb: 'ruby',
    java: 'java-source',
    php: 'php',
    c: 'c',
    cpp: 'cpp',
    cs: 'csharp',
    go: 'go',
    swift: 'swift',
    kt: 'kotlin',
    rs: 'rust',
    sql: 'sql',
    ps: 'powershell',
    sh: 'shellscript',
    fs: 'fsharp',
    vb: 'vbnet',
    lua: 'lua',
    scala: 'scala'

  }

  return scriptTypes[fileExtension]
}

// document.getElementById('save-btn').addEventListener('click', function () {
//    const activeTab = document.querySelector('.nav-link.active').id;
//    let fileContent;

//    switch (activeTab) {
//        case 'document-editor-tab':
//            fileContent = quill.root.innerHTML;
//            break;
//        case 'code-editor-tab':
//            fileContent = codeEditor.getValue();
//            break;
//        // TODO: Handle saving image data here.
//    }

//    const saveUrl = '/api/file/save';
//    const data = { projectId: selectedProjectId, fileName: selectedFileName, fileContent };

//    saveFileContent(saveUrl, data);
// });
document.getElementById('code-editor-tab').addEventListener('shown.bs.tab', function () {
  if (codeEditor) codeEditor.layout()
})
