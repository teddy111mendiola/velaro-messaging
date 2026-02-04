module.exports = {
  root: true,
  env: {
    browser: true,
    node: true
  },
  ignorePatterns: ["*config.*", ".eslintrc.js"],
  parser: "@typescript-eslint/parser",
  parserOptions: {
    project: "tsconfig.json",
    tsconfigRootDir: __dirname,
    sourceType: "module"
  },
  plugins: ["@typescript-eslint", "prettier", "react", "react-hooks"],
  extends: [
    "eslint:recommended",
    "plugin:@typescript-eslint/eslint-recommended",
    "plugin:@typescript-eslint/recommended",
    "plugin:prettier/recommended",
    "plugin:react/recommended",
    "plugin:react-hooks/recommended"
  ],
  settings: {
    react: {
      version: "detect"
    }
  },
  rules: {
    "prettier/prettier": "warn",
    "react-hooks/rules-of-hooks": "error",
    "react-hooks/exhaustive-deps": "warn",
    "@typescript-eslint/explicit-module-boundary-types": "off",
    "@typescript-eslint/no-non-null-assertion": "off",
    "@typescript-eslint/no-empty-function": "off",
    "@typescript-eslint/no-explicit-any": "off",
    "@typescript-eslint/no-unused-vars": "off"

    // "@typescript-eslint/member-delimiter-style": [
    //   "warn",
    //   {
    //     multiline: {
    //       delimiter: "semi",
    //       requireLast: true
    //     },
    //     singleline: {
    //       delimiter: "semi",
    //       requireLast: false
    //     }
    //   }
    // ],
    // "@typescript-eslint/quotes": ["warn", "double"],
    // "@typescript-eslint/semi": ["off"],
    // "@typescript-eslint/no-explicit-any": "off",
    // curly: "warn",
    // eqeqeq: ["warn", "always"],
    // "no-redeclare": "warn",
    // "no-unused-expressions": "warn"
  }
};
