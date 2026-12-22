import { defineConfig } from 'vitest/config';

export default defineConfig({
    test: {
        include: ['src/**/*.spec.ts'],
        coverage: { include: ['src/**/*.ts'], exclude: ['src/testing/**'], reporter: ['text', 'lcov', 'cobertura'] },
        environmentOptions: {
            happyDOM: { settings: { handleDisabledFileLoadingAsSuccess: true } }
        }
    }
});
