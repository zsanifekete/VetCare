import { useEffect, useState, type FormEvent } from 'react';
import { Button, Card, CardContent, Snackbar, TextField } from '@mui/material';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiService, errorMessage } from '../api';
import { ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';
import type { ClinicSettings } from '../types';

type SettingsForm = Omit<ClinicSettings, 'updatedAt'>;
const emptySettings: SettingsForm = {
  clinicName: '',
  address: '',
  phoneNumber: '',
  email: '',
  website: '',
  openingHours: '',
  timeZoneId: 'Europe/Budapest',
};

export function AdminSettingsPage() {
  const client = useQueryClient();
  const query = useQuery({ queryKey: ['admin-clinic-settings'], queryFn: apiService.adminClinicSettings });
  const [form, setForm] = useState<SettingsForm>(emptySettings);
  const [message, setMessage] = useState('');
  useEffect(() => {
    if (query.data) {
      const { updatedAt: _updatedAt, ...settings } = query.data;
      setForm(settings);
    }
  }, [query.data]);
  const update = useMutation({
    mutationFn: apiService.updateAdminClinicSettings,
    onSuccess: async () => {
      await client.invalidateQueries({ queryKey: ['admin-clinic-settings'] });
      setMessage('A rendelő beállításai elmentve.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const submit = (event: FormEvent) => {
    event.preventDefault();
    update.mutate(form);
  };

  if (query.isPending) return <Loading />;
  if (query.isError) return <ErrorState error={query.error} onRetry={() => query.refetch()} />;

  return <>
    <PageHeading
      eyebrow="RENDELŐI ADMINISZTRÁCIÓ"
      title="Rendelőbeállítások"
      description="A rendelő elérhetőségeinek és nyitvatartásának szerkesztése."
    />
    <Card className="table-card"><CardContent>
      {!query.data && <p className="panel-subtitle">A beállítások még nincsenek rögzítve. Mentés után az adatok az adatbázisban lesznek tárolva.</p>}
      <form className="dialog-form" onSubmit={submit}>
        <TextField label="Rendelő neve" value={form.clinicName} onChange={event => setForm({ ...form, clinicName: event.target.value })} required fullWidth />
        <TextField label="Cím" value={form.address} onChange={event => setForm({ ...form, address: event.target.value })} fullWidth />
        <div className="form-two">
          <TextField label="Telefonszám" value={form.phoneNumber} onChange={event => setForm({ ...form, phoneNumber: event.target.value })} fullWidth />
          <TextField label="E-mail cím" type="email" value={form.email} onChange={event => setForm({ ...form, email: event.target.value })} fullWidth />
        </div>
        <div className="form-two">
          <TextField label="Weboldal" type="url" value={form.website} onChange={event => setForm({ ...form, website: event.target.value })} fullWidth />
          <TextField label="Időzóna" value={form.timeZoneId} onChange={event => setForm({ ...form, timeZoneId: event.target.value })} helperText="Például: Europe/Budapest" required fullWidth />
        </div>
        <TextField label="Nyitvatartás" value={form.openingHours} onChange={event => setForm({ ...form, openingHours: event.target.value })} multiline minRows={3} fullWidth />
        <Button type="submit" variant="contained" disabled={update.isPending}>{update.isPending ? 'Mentés…' : 'Beállítások mentése'}</Button>
      </form>
    </CardContent></Card>
    <Snackbar open={Boolean(message)} autoHideDuration={5000} onClose={() => setMessage('')} message={message} />
  </>;
}
