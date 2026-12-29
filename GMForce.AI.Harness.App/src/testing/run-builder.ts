import type { Run } from '../run';

export class RunBuilder {
    static readonly build = (changes: Partial<Run>): Run => ({
        id: '1',
        reference: 'AB#1',
        title: 'Title',
        ticketUrl: 'https://boards.example/1',
        status: 'Failed',
        isFinished: true,
        isWaitingForHuman: false,
        canRetry: true,
        createdAt: '2026-12-18T10:00:00Z',
        finishedAt: null,
        round: 1,
        repairRounds: 0,
        cost: 0,
        activity: null,
        reason: null,
        missing: [],
        pullRequestUrl: null,
        ...changes
    });
}
