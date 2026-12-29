import { describe, expect, it } from 'vitest';
import { RunGroups } from './run-groups';
import { RunBuilder } from './testing/run-builder';

const idsOf = (groups: RunGroups): Record<string, string[]> => ({
    waiting: groups.waiting.map(item => item.id),
    unsolved: groups.unsolved.map(item => item.id),
    active: groups.active.map(item => item.id),
    finished: groups.finished.map(item => item.id)
});

describe('RunGroups', () => {
    it.each([
        {
            name: 'separates waiting, unsolved, running and completed runs',
            runs: [
                RunBuilder.build({ id: '1', reference: 'AB#1', status: 'Sent back' }),
                RunBuilder.build({ id: '2', reference: 'AB#2', status: 'Failed' }),
                RunBuilder.build({ id: '3', reference: 'AB#3', status: 'Queued', isFinished: false }),
                RunBuilder.build({ id: '4', reference: 'AB#4', status: 'Completed' }),
                RunBuilder.build({ id: '5', reference: 'AB#5', status: 'Waiting for you', isFinished: false, isWaitingForHuman: true })
            ],
            expected: { waiting: ['5'], unsolved: ['1', '2'], active: ['3'], finished: ['4'] }
        },
        {
            name: 'leaves an ending alone once the ticket runs again',
            runs: [
                RunBuilder.build({ id: 'new', status: 'Estimation', isFinished: false }),
                RunBuilder.build({ id: 'old', status: 'Sent back' })
            ],
            expected: { waiting: [], unsolved: [], active: ['new'], finished: ['old'] }
        }
    ])('$name', ({ runs, expected }) => {
        expect(idsOf(new RunGroups(runs))).toEqual(expected);
    });
});
