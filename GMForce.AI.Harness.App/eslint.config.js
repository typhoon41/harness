import defaultConfiguration from '@typhoon41/eslint-config';
import { defineConfig } from 'eslint/config';

export default defineConfig([
    {
        ignores: ['dist/**', 'eslint.config.js']
    },
    ...defaultConfiguration
]);
