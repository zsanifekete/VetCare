import { useMemo, useState } from 'react';
import { TextField, Card, CardContent } from '@mui/material';
import SearchRoundedIcon from '@mui/icons-material/SearchRounded';
import { useQuery } from '@tanstack/react-query';
import { apiService } from '../api';
import { EmptyState, ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';
import { AppointmentStatusChip } from '../components/StatusChip';

const appointmentTypes = ['', 'Általános vizsgálat', 'Oltás', 'Kontroll', 'Sürgősségi', 'Labor', 'Fogászat', 'Egyéb'];
const dateTime = new Intl.DateTimeFormat('hu-HU', {
  year: 'numeric',
  month: 'short',
  day: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
});

export function AdminAppointmentsPage() {
  const appointments = useQuery({ queryKey: ['appointments'], queryFn: apiService.appointments });
  const pets = useQuery({ queryKey: ['pets'], queryFn: () => apiService.pets() });
  const veterinarians = useQuery({ queryKey: ['veterinarians'], queryFn: apiService.veterinarians });
  const [search, setSearch] = useState('');
  const visible = useMemo(() => appointments.data?.filter(appointment => {
    const petName = pets.data?.find(pet => pet.id === appointment.petId)?.name ?? '';
    return `${petName} ${appointment.reason ?? ''}`.toLowerCase().includes(search.toLowerCase());
  }), [appointments.data, pets.data, search]);

  return <>
    <PageHeading
      eyebrow="RENDELŐI NAPTÁR"
      title="Időpontok"
      description="Időpontok megtekintése. Az Admin nem módosíthatja és nem mondhatja le őket."
    />
    <Card className="table-card">
      <CardContent>
        <div className="table-toolbar">
          <div><strong>{appointments.data?.length ?? 0} időpont</strong><span> · csak olvasható</span></div>
          <TextField
            size="small"
            placeholder="Keresés kisállat neve vagy indok alapján"
            value={search}
            onChange={event => setSearch(event.target.value)}
            InputProps={{ startAdornment: <SearchRoundedIcon className="search-icon" /> }}
          />
        </div>
        {appointments.isPending || pets.isPending || veterinarians.isPending
          ? <Loading />
          : appointments.isError
            ? <ErrorState error={appointments.error} onRetry={() => appointments.refetch()} />
            : pets.isError
              ? <ErrorState error={pets.error} onRetry={() => pets.refetch()} />
              : veterinarians.isError
                ? <ErrorState error={veterinarians.error} onRetry={() => veterinarians.refetch()} />
                : !visible?.length
                  ? <EmptyState title={search ? 'Nincs találat' : 'Nincs időpont'} description={search ? 'Módosítsd a keresést, és próbáld újra.' : 'A lefoglalt vizitek itt jelennek meg.'} />
                  : <div className="table-scroll">
                    <table className="data-table">
                      <thead><tr><th>DÁTUM ÉS IDŐ</th><th>KISÁLLAT</th><th>TÍPUS</th><th>ÁLLATORVOS</th><th>ÁLLAPOT</th><th>INDOK</th></tr></thead>
                      <tbody>{visible.map(appointment => {
                        const pet = pets.data?.find(item => item.id === appointment.petId);
                        const veterinarian = veterinarians.data?.find(item => item.id === appointment.veterinarianId);
                        return <tr key={appointment.id}>
                          <td><strong>{dateTime.format(new Date(appointment.startAt))}</strong></td>
                          <td>{pet?.name ?? '—'}</td>
                          <td>{appointmentTypes[appointment.appointmentType] ?? 'Egyéb'}</td>
                          <td>{veterinarian ? `${veterinarian.firstName} ${veterinarian.lastName}` : '—'}</td>
                          <td><AppointmentStatusChip status={appointment.status} /></td>
                          <td>{appointment.reason || '—'}</td>
                        </tr>;
                      })}</tbody>
                    </table>
                  </div>}
      </CardContent>
    </Card>
  </>;
}
