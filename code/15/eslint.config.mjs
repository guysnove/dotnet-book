// ESLint: finds likely mistakes in JavaScript. Run:  npx eslint .
import js from "@eslint/js";
import globals from "globals";

export default [
  js.configs.recommended,
  {
    files: ["**/*.js"],
    languageOptions: { globals: { ...globals.browser, ...globals.node } },
    rules: { eqeqeq: "error" }, // always === and !==
  },
];
