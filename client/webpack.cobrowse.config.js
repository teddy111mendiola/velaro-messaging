const path = require('path');

module.exports = {
  entry: './src/cobrowse/cobrowse-lib.ts',
  output: {
    filename: 'cobrowse.js',
    path: path.resolve(__dirname, 'public/dist'),
    library: 'CobrowseLib',
    libraryTarget: 'umd',
  },
  resolve: {
    extensions: ['.ts', '.tsx', '.js'],
  },
  module: {
    rules: [
      {
        test: /\.tsx?$/,
        use: 'ts-loader',
        exclude: /node_modules/,
      },
    ],
  },
  mode: 'production',
};