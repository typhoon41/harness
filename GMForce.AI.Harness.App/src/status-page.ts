import type { Overview } from './overview';
import { OverviewSummary } from './overview-summary';
import { PageElements } from './page-elements';
import type { Run } from './run';
import type { RunCard } from './run-card';
import { RunGroups } from './run-groups';
import type { RunsApi } from './runs-api';

export class StatusPage {
    private static readonly interval = 5000;

    private isPaused = false;
    private shown = '';

    constructor(private readonly api: RunsApi, private readonly card: RunCard) {
    }

    readonly start = async(): Promise<void> => {
        const updates = PageElements.find<HTMLButtonElement>(document, '#updates');
        updates.addEventListener('click', () => {
            this.isPaused = !this.isPaused;
            updates.setAttribute('aria-pressed', String(this.isPaused));
            updates.classList.toggle('selected', this.isPaused);
        });
        PageElements.find(document, '#main-content').addEventListener('click', this.act);
        setInterval(this.update, StatusPage.interval);
        await this.refresh();
    };

    readonly refresh = async(): Promise<void> => {
        try {
            this.render(await this.api.observe());
        } catch {
            this.warn('The harness does not answer. The page keeps trying.');
        }
    };

    private readonly update = async(): Promise<void> => {
        if (!this.isPaused) {
            await this.refresh();
        }
    };

    private readonly act = async(event: Event): Promise<void> => {
        const button = event.target;
        if (!(button instanceof HTMLButtonElement)) {
            return;
        }
        button.disabled = true;
        try {
            await (button.matches('.retry') ? this.api.retry(button.value) : this.api.cancel(button.value));
            this.shown = '';
            await this.refresh();
        } catch {
            button.disabled = false;
            this.warn('That did not work. The run may have changed in the meantime.');
        }
    };

    private readonly warn = (text: string | null): void => {
        PageElements.show(PageElements.find(document, '#notice'), text);
    };

    /** Leaves unchanged lists alone, so that focus and selection survive an update. */
    private readonly render = (overview: Overview): void => {
        PageElements.find(document, '#summary').textContent = OverviewSummary.of(overview);
        this.warn(overview.problem);
        const next = JSON.stringify(overview.runs);
        if (next === this.shown) {
            return;
        }
        this.shown = next;
        const focused = document.activeElement instanceof HTMLButtonElement ? document.activeElement.value : '';
        const groups = new RunGroups(overview.runs);
        this.fill('#waiting', groups.waiting);
        this.fill('#unsolved', groups.unsolved);
        this.fill('#active', groups.active);
        this.fill('#finished', groups.finished);
        if (focused) {
            const button = document.querySelector<HTMLButtonElement>(`button[value="${CSS.escape(focused)}"]:not([hidden])`);
            (button ?? PageElements.find<HTMLElement>(document, '#main-content')).focus();
        }
    };

    private readonly fill = (selector: string, runs: readonly Run[]): void => {
        const list = PageElements.find<HTMLElement>(document, selector);
        list.replaceChildren(...runs.map(this.card.create));
        PageElements.find<HTMLElement>(document, `.run-group:has(${selector})`).hidden = runs.length === 0;
    };
}
