import { PageElements } from './page-elements';
import { RunCard } from './run-card';
import { RunsApi } from './runs-api';
import { StatusPage } from './status-page';

const card = new RunCard(PageElements.find<HTMLTemplateElement>(document, '#run'));
await new StatusPage(new RunsApi(), card).start();
