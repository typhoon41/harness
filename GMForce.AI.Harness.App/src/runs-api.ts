import type { Overview } from './overview';

export class RunsApi {
    private static readonly address = 'api/runs';

    readonly observe = async(): Promise<Overview> => {
        const response = await this.send(RunsApi.address, 'GET');
        return await response.json() as Overview;
    };

    readonly retry = async(id: string): Promise<void> => {
        await this.send(`${RunsApi.address}/${id}/retry`, 'POST');
    };

    readonly cancel = async(id: string): Promise<void> => {
        await this.send(`${RunsApi.address}/${id}/cancel`, 'POST');
    };

    private readonly send = async(address: string, method: string): Promise<Response> => {
        const response = await fetch(address, { method });
        if (!response.ok) {
            throw new Error(`The harness answered ${response.status}.`);
        }
        return response;
    };
}
