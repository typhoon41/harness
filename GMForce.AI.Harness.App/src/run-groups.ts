import type { Run } from './run';

/** Sorts runs, newest first, into what waits for an answer, what ended badly, what is going on and what is over. */
export class RunGroups {
    private static readonly endingsToSolve: readonly string[] = ['Sent back', 'Failed'];

    readonly waiting: readonly Run[];
    readonly unsolved: readonly Run[];
    readonly active: readonly Run[];
    readonly finished: readonly Run[];

    constructor(runs: readonly Run[]) {
        const latest = new Map([...runs].reverse().map(run => [run.reference, run.id]));
        const isUnsolved = (run: Run): boolean => RunGroups.endingsToSolve.includes(run.status) && latest.get(run.reference) === run.id;

        this.waiting = runs.filter(run => run.isWaitingForHuman);
        this.unsolved = runs.filter(isUnsolved);
        this.active = runs.filter(run => !run.isFinished && !run.isWaitingForHuman);
        this.finished = runs.filter(run => run.isFinished && !isUnsolved(run));
    }
}
