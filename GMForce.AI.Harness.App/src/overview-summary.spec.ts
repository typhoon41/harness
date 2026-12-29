import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import type { Overview } from './overview';
import { OverviewSummary } from './overview-summary';

const time = '2026-12-29T10:00:00Z';
const whyNoTicket = 'No place is free.';

const overviewWith = (changes: Partial<Overview>): Overview =>
    ({ lastPoll: null, problem: null, pausedUntil: null, whyNoTicket: null, runs: [], ...changes });

/** The real format depends on the language and the time zone of the computer. */
const fixTimeFormat = (): void => {
    vi.spyOn(Date.prototype, 'toLocaleTimeString').mockReturnValue('10:00');
};

describe('OverviewSummary', () => {
    beforeEach(fixTimeFormat);

    afterEach(() => {
        vi.restoreAllMocks();
    });

    it.each([
        { overview: overviewWith({}), text: 'Starting. No tickets read yet.' },
        { overview: overviewWith({ lastPoll: time }), text: 'Tickets last read at 10:00.' },
        { overview: overviewWith({ lastPoll: time, whyNoTicket }), text: 'Tickets last read at 10:00. No place is free.' },
        { overview: overviewWith({ pausedUntil: time, whyNoTicket }), text: 'The usage allowance is spent. Work continues at 10:00.' }
    ])('says "$text"', ({ overview, text }) => {
        expect(OverviewSummary.of(overview)).toEqual(text);
    });
});
