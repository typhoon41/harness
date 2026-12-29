// @vitest-environment happy-dom
import { readFileSync } from 'node:fs';
import { describe, expect, it } from 'vitest';
import { PageElements } from './page-elements';
import type { Run } from './run';
import { RunCard } from './run-card';
import { RunBuilder } from './testing/run-builder';

const hostile = '<img src=x onerror=alert(1)>';

const cardOf = (run: Run): HTMLElement => {
    const page = new DOMParser().parseFromString(readFileSync('src/index.html', 'utf8'), 'text/html');
    return new RunCard(PageElements.find(page, '#run')).create(run);
};

/** The date and the cost before it depend on the language of the computer. */
const roundsOn = (card: HTMLElement): string =>
    /, round: .*$/v.exec(PageElements.find(card, '.run-facts').textContent)?.[0] ?? '';

describe('RunCard', () => {
    it('shows markup from a ticket as text', () => {
        const card = cardOf(RunBuilder.build({ title: hostile, reason: hostile }));

        expect({
            images: card.querySelectorAll('img').length,
            title: card.querySelector('.ticket-link')?.textContent,
            reason: card.querySelector('.run-detail')?.textContent
        }).toEqual({ images: 0, title: `AB#1 ${hostile}`, reason: hostile });
    });

    it('separates the question from how to answer it', () => {
        const card = cardOf(RunBuilder.build({ reason: 'Red or blue?', activity: 'Answer on the pull request.' }));

        expect(card.querySelector('.run-detail')?.textContent).toEqual('Red or blue?\nAnswer on the pull request.');
    });

    it.each([
        { round: 1, repairRounds: 0, facts: '' },
        { round: 3, repairRounds: 1, facts: ', round: 3, repair rounds: 1' }
    ])('counts $round rounds and $repairRounds repairs as "$facts"', ({ round, repairRounds, facts }) => {
        const card = cardOf(RunBuilder.build({ round, repairRounds }));

        expect(roundsOn(card)).toEqual(facts);
    });
});

describe('RunCard buttons', () => {
    it.each([
        { name: 'a failed run', run: RunBuilder.build({}), offered: ['Retry AB#1'] },
        { name: 'a running one', run: RunBuilder.build({ canRetry: false, isFinished: false }), offered: ['Stop AB#1'] },
        { name: 'a completed one', run: RunBuilder.build({ canRetry: false }), offered: [] }
    ])('offers $offered for $name', ({ run, offered }) => {
        const buttons = [...cardOf(run).querySelectorAll('button:not([hidden])')];

        expect(buttons.map(button => button.getAttribute('aria-label'))).toEqual(offered);
    });
});
