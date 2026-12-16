import { useState } from 'react';
import { Button, Card, CardContent } from '@mui/material';
import { useQuery } from '@tanstack/react-query';
import { apiService } from '../api';
import { EmptyState, ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';

const pageSize = 50;
const dateTime = new Intl.DateTimeFormat('hu-HU', {
  year: 'numeric',
  month: 'short',
  day: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
});

export function AdminAuditPage() {
  const [skip, setSkip] = useState(0);
  const query = useQuery({
    queryKey: ['admin-audit-logs', skip],
    queryFn: () => apiService.auditLogs(skip, pageSize),
  });

  return <>
    <PageHeading
      eyebrow="BIZTONSÁGI NAPLÓ"
      title="Auditnapló"
      description="Az adminisztrátori módosítások időrendben. A naplóbejegyzések nem szerkeszthetők és nem törölhetők."
    />
    <Card className="table-card"><CardContent>
      {query.isPending
        ? <Loading />
        : query.isError
          ? <ErrorState error={query.error} onRetry={() => query.refetch()} />
          : !query.data?.length
            ? <EmptyState title="Még nincs naplóbejegyzés" description="A rögzített adminisztrátori műveletek itt fognak megjelenni." />
            : <div className="table-scroll"><table className="data-table">
              <thead><tr><th>IDŐPONT</th><th>FELHASZNÁLÓ</th><th>MŰVELET</th><th>ADATTÍPUS</th><th>AZONOSÍTÓ</th></tr></thead>
              <tbody>{query.data.map(entry => <tr key={entry.id}>
                <td>{dateTime.format(new Date(entry.createdAt))}</td>
                <td><strong>{entry.actorName}</strong><span className="muted-id">{entry.actorId}</span></td>
                <td>{entry.action}</td><td>{entry.entityType}</td><td className="muted-id">{entry.entityId}</td>
              </tr>)}</tbody>
            </table></div>}
      <div className="table-toolbar">
        <span>{skip + 1}–{skip + (query.data?.length ?? 0)} bejegyzés</span>
        <div>
          <Button onClick={() => setSkip(Math.max(0, skip - pageSize))} disabled={skip === 0}>Előző</Button>
          <Button onClick={() => setSkip(skip + pageSize)} disabled={!query.data || query.data.length < pageSize}>Következő</Button>
        </div>
      </div>
    </CardContent></Card>
  </>;
}
