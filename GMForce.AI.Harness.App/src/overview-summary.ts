import type { Overview } from './overview';

export class OverviewSummary {
    private static readonly time = (value: string): string =>
        new Date(value).toLocaleTimeString(undefined, { hour: '2-digit', minute: '2-digit' });

    static readonly of = (overview: Overview): string => {
        if (overview.pausedUntil) {
            return `The usage allowance is spent. Work continues at ${OverviewSummary.time(overview.pausedUntil)}.`;
        }
        const reading = overview.lastPoll
            ? `Tickets last read at ${OverviewSummary.time(overview.lastPoll)}.`
            : 'Starting. No tickets read yet.';
        return [reading, overview.whyNoTicket].filter(Boolean).join(' ');
    };
}
