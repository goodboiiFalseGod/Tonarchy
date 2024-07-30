const path = require('path');
const CopyPlugin = require("copy-webpack-plugin");
const webpack = require('webpack');

const config = {
  entry: './src/index.ts',
  output: {
    filename: 'tonarchy-lib.js',
    path: path.resolve(__dirname, '../Assets/WebGLTemplates/TonarchyMiniGame/js'),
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
  resolve: {
    extensions: ['.tsx', '.ts', '.js'],
    fallback: {
      "crypto": require.resolve("crypto-browserify"),
      "stream": require.resolve("stream-browserify"),
      "assert": require.resolve("assert"),
      "http": require.resolve("stream-http"),
      "https": require.resolve("https-browserify"),
      "os": require.resolve("os-browserify"),
      "url": require.resolve("url"),
      "buffer": require.resolve("buffer")
    }
  },
  plugins: [
    new webpack.ProvidePlugin({
      process: 'process/browser',
      Buffer: ['buffer', 'Buffer'],
    }),
  ],
  devtool: 'inline-source-map',
};

module.exports = config;
