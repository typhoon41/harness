import type { Run } from './run';

export interface Overview {
    readonly lastPoll: string | null;
    readonly problem: string | null;
    readonly pausedUntil: string | null;
    readonly whyNoTicket: string | null;
    readonly runs: readonly Run[];
}
