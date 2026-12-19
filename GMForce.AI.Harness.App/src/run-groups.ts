import type { Run } from './run';

/** Sorts runs, newest first, into what waits for a person, what is going on and what is over. */
export class RunGroups {
    private static readonly waitingStatuses: readonly string[] = ['Sent back', 'Failed'];

    readonly attention: readonly Run[];
    readonly active: readonly Run[];
    readonly finished: readonly Run[];

    constructor(runs: readonly Run[]) {
        const latest = new Map([...runs].reverse().map(run => [run.reference, run.id]));
        const needsAttention = (run: Run): boolean =>
            RunGroups.waitingStatuses.includes(run.status) && latest.get(run.reference) === run.id;

        this.attention = runs.filter(needsAttention);
        this.active = runs.filter(run => !run.isFinished);
        this.finished = runs.filter(run => run.isFinished && !needsAttention(run));
    }
}
