import { useState } from 'react';
import { Alert, Card, CardContent, TextField } from '@mui/material';
import { useQuery } from '@tanstack/react-query';
import { apiService } from '../api';
import { ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';

const localDateValue = (date: Date) => {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
};

const date = new Date();
const defaultTo = localDateValue(date);
date.setDate(date.getDate() - 29);
const defaultFrom = localDateValue(date);

export function AdminReportsPage() {
  const [fromDate, setFromDate] = useState(defaultFrom);
  const [toDate, setToDate] = useState(defaultTo);
  const invalidRange = !fromDate || !toDate || fromDate > toDate;
  const query = useQuery({
    queryKey: ['admin-reports', fromDate, toDate],
    queryFn: () => apiService.adminReports(fromDate, toDate),
    enabled: !invalidRange,
  });

  return <>
    <PageHeading
      eyebrow="RENDELŐI ÁTTEKINTÉS"
      title="Riportok"
      description="Időszakos, adatbázisból számolt összesítések a rendelő működéséről."
    />
    <Card className="table-card"><CardContent>
      <div className="form-two">
        <TextField label="Kezdő dátum" type="date" value={fromDate} onChange={event => setFromDate(event.target.value)} InputLabelProps={{ shrink: true }} />
        <TextField label="Záró dátum" type="date" value={toDate} onChange={event => setToDate(event.target.value)} InputLabelProps={{ shrink: true }} />
      </div>
      {invalidRange
        ? <Alert severity="warning">A dátumtartomány megadásánál a kezdőnap nem lehet később a zárónapnál.</Alert>
        : query.isPending
          ? <Loading />
          : query.isError
            ? <ErrorState error={query.error} onRetry={() => query.refetch()} />
            : query.data && <>
              <p className="panel-subtitle">A kiválasztott időszakban ({query.data.fromDate} – {query.data.toDate})</p>
              <div className="stats-grid">
                <Card className="stat-card"><CardContent><div className="stat-top"><span>Új gazdik</span></div><strong className="stat-value">{query.data.newOwners}</strong><span className="stat-note">létrehozott fiók</span></CardContent></Card>
                <Card className="stat-card"><CardContent><div className="stat-top"><span>Új kisállatok</span></div><strong className="stat-value">{query.data.newPets}</strong><span className="stat-note">rögzített adatlap</span></CardContent></Card>
                <Card className="stat-card"><CardContent><div className="stat-top"><span>Időpontok összesen</span></div><strong className="stat-value">{query.data.appointments}</strong><span className="stat-note">időszakhoz tartozó foglalás</span></CardContent></Card>
              </div>
              <div className="table-scroll"><table className="data-table">
                <thead><tr><th>ÁLLAPOT</th><th>DARABSZÁM</th></tr></thead>
                <tbody>
                  <tr><td>Ütemezett</td><td>{query.data.scheduledAppointments}</td></tr>
                  <tr><td>Megerősített</td><td>{query.data.confirmedAppointments}</td></tr>
                  <tr><td>Lezárt</td><td>{query.data.completedAppointments}</td></tr>
                  <tr><td>Lemondott</td><td>{query.data.cancelledAppointments}</td></tr>
                  <tr><td>Meg nem jelent</td><td>{query.data.noShowAppointments}</td></tr>
                </tbody>
              </table></div>
            </>}
    </CardContent></Card>
  </>;
}
