import type { MissingDetail } from './missing-detail';

export interface Run {
    readonly id: string;
    readonly reference: string;
    readonly title: string;
    readonly ticketUrl: string;
    readonly status: string;
    readonly isFinished: boolean;
    readonly isWaitingForHuman: boolean;
    readonly canRetry: boolean;
    readonly createdAt: string;
    readonly finishedAt: string | null;
    readonly round: number;
    readonly repairRounds: number;
    readonly cost: number;
    readonly activity: string | null;
    readonly reason: string | null;
    readonly missing: readonly MissingDetail[];
    readonly pullRequestUrl: string | null;
}
