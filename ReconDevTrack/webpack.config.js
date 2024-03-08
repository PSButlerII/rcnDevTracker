const path = require('path')
const CopyWebpackPlugin = require('copy-webpack-plugin')
const MonacoWebpackPlugin = require('monaco-editor-webpack-plugin')

module.exports = {
  mode: 'development',
  entry: {
    docEditor: './ReconDevTrack/wwwroot/js/OpenDocumentEditor.js',
    chat: './ReconDevTrack/wwwroot/js/chat.js',
    chatMjs: './ReconDevTrack/wwwroot/js/chat.mjs'
  },
  output: {
    filename: '[name].bundle.js',
    path: path.resolve(__dirname, './wwwroot/webpack/dist')
  },
  resolve: {
    extensions: ['.js', '.mjs']

  },
  module: {
    rules: [
      {
        test: /\.m?js$/,
        exclude: /(node_modules|bower_components)/,
        use: {
          loader: 'babel-loader',
          options: {
            presets: ['@babel/preset-env']
          }
        }
      }
    ]
  },
  plugins: [
    new CopyWebpackPlugin({
      patterns: [{ from: '/monaco-editor/min/vs', to: 'vs' }]
    }),
    new MonacoWebpackPlugin()
  ]
}
