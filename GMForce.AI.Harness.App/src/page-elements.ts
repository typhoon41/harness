export class PageElements {
    static readonly find = <T extends Element>(parent: ParentNode, selector: string): T => {
        const result = parent.querySelector<T>(selector);
        if (!result) {
            throw new Error(`The page has no element '${selector}'.`);
        }
        return result;
    };

    /** Shows the text, or hides the element when there is none. */
    static readonly show = (element: HTMLElement, text: string | null): void => {
        element.textContent = text;
        element.hidden = !text;
    };
}
