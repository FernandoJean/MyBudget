import js from '@eslint/js'
import globals from 'globals'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import tseslint from 'typescript-eslint' // Importação necessária
import storybook from "eslint-plugin-storybook"

export default tseslint.config(
  { ignores: ['dist', '.storybook'] },
  {
    // AQUI ESTÁ O SEGREDO: Adicionar suporte a arquivos TS e TSX
    extends: [
      js.configs.recommended, 
      ...tseslint.configs.recommended
    ],
    files: ['**/*.{ts,tsx,js,jsx}'], 
    languageOptions: {
      ecmaVersion: 2020,
      globals: globals.browser,
      // O parser do TypeScript resolve o erro de "Unexpected token"
      parser: tseslint.parser, 
    },
    plugins: {
      'react-hooks': reactHooks,
      'react-refresh': reactRefresh,
    },
    rules: {
      ...reactHooks.configs.recommended.rules,
      'react-refresh/only-export-components': [
        'warn',
        { allowConstantExport: true },
      ],
    },
  },
  // Mantém a configuração do Storybook por último
  ...storybook.configs["flat/recommended"],
)