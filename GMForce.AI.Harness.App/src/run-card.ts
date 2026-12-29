import type { MissingDetail } from './missing-detail';
import { PageElements } from './page-elements';
import type { Run } from './run';

/** Fills the page's template for one run. Texts come from tickets and models, so they are only ever set as text. */
export class RunCard {
    private static readonly facts = (run: Run): string => {
        const started = new Date(run.createdAt).toLocaleString(undefined, { dateStyle: 'medium', timeStyle: 'short' });
        const cost = run.cost.toLocaleString(undefined, { style: 'currency', currency: 'USD' });
        const round = run.round > 1 ? `, round: ${run.round}` : '';
        const repairs = run.repairRounds > 0 ? `, repair rounds: ${run.repairRounds}` : '';
        return `Started ${started}, ${cost}${round}${repairs}`;
    };

    private static readonly missingItem = (detail: MissingDetail): HTMLLIElement => {
        const result = document.createElement('li');
        result.textContent = `${detail.what} Suggestion: ${detail.suggestion}`;
        return result;
    };

    constructor(private readonly template: HTMLTemplateElement) {
    }

    readonly create = (run: Run): HTMLElement => {
        const card = PageElements.find<HTMLElement>(this.template.content.cloneNode(true) as DocumentFragment, '.run');
        this.describe(card, run);
        this.link(card, run);
        this.offer(card, '.retry', run, run.canRetry);
        this.offer(card, '.cancel', run, !run.isFinished);
        return card;
    };

    private readonly describe = (card: HTMLElement, run: Run): void => {
        PageElements.show(PageElements.find(card, '.run-status'), run.status);
        PageElements.show(PageElements.find(card, '.run-facts'), RunCard.facts(run));
        PageElements.show(PageElements.find(card, '.run-detail'), [run.reason, run.activity].filter(Boolean).join('\n'));
        const missing = PageElements.find<HTMLElement>(card, '.missing-list');
        missing.hidden = run.missing.length === 0;
        missing.replaceChildren(...run.missing.map(RunCard.missingItem));
    };

    private readonly link = (card: HTMLElement, run: Run): void => {
        const ticket = PageElements.find<HTMLAnchorElement>(card, '.ticket-link');
        ticket.href = run.ticketUrl;
        ticket.textContent = `${run.reference} ${run.title}`;
        if (run.pullRequestUrl) {
            const pullRequest = PageElements.find<HTMLAnchorElement>(card, '.pull-request-link');
            pullRequest.href = run.pullRequestUrl;
            pullRequest.setAttribute('aria-label', `Pull request for ${run.reference}`);
            PageElements.find<HTMLElement>(card, '.pull-request').hidden = false;
        }
    };

    private readonly offer = (card: HTMLElement, selector: string, run: Run, isOffered: boolean): void => {
        const button = PageElements.find<HTMLButtonElement>(card, selector);
        button.hidden = !isOffered;
        button.value = run.id;
        button.setAttribute('aria-label', `${button.textContent} ${run.reference}`);
    };
}
