import { useMemo, useState, type FormEvent } from 'react';
import {
  Button,
  Card,
  CardContent,
  Checkbox,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControlLabel,
  Snackbar,
  TextField,
} from '@mui/material';
import SearchRoundedIcon from '@mui/icons-material/SearchRounded';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiService, errorMessage } from '../api';
import { EmptyState, ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';
import type { ServiceOffering } from '../types';

type OfferingInput = Pick<ServiceOffering, 'name' | 'description' | 'durationMinutes' | 'price'>;
const emptyForm: OfferingInput = { name: '', description: '', durationMinutes: 30, price: 0 };

export function AdminServicesPage() {
  const client = useQueryClient();
  const [includeInactive, setIncludeInactive] = useState(false);
  const query = useQuery({
    queryKey: ['service-offerings', includeInactive],
    queryFn: () => apiService.serviceOfferings(includeInactive),
  });
  const [search, setSearch] = useState('');
  const [formOpen, setFormOpen] = useState(false);
  const [editing, setEditing] = useState<ServiceOffering | null>(null);
  const [form, setForm] = useState<OfferingInput>(emptyForm);
  const [message, setMessage] = useState('');

  const refresh = () => client.invalidateQueries({ queryKey: ['service-offerings'] });
  const save = useMutation({
    mutationFn: ({ id, data }: { id?: string; data: OfferingInput }) =>
      id ? apiService.updateServiceOffering(id, data) : apiService.createServiceOffering(data),
    onSuccess: async () => {
      await refresh();
      setFormOpen(false);
      setEditing(null);
      setMessage(editing ? 'A szolgáltatás frissült.' : 'A szolgáltatás létrejött.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const deactivate = useMutation({
    mutationFn: apiService.deactivateServiceOffering,
    onSuccess: async () => { await refresh(); setMessage('A szolgáltatás inaktív lett.'); },
    onError: error => setMessage(errorMessage(error)),
  });
  const reactivate = useMutation({
    mutationFn: apiService.reactivateServiceOffering,
    onSuccess: async () => { await refresh(); setMessage('A szolgáltatás újraaktiválva.'); },
    onError: error => setMessage(errorMessage(error)),
  });

  const visible = useMemo(() => query.data?.filter(item =>
    `${item.name} ${item.description}`.toLowerCase().includes(search.toLowerCase()),
  ), [query.data, search]);

  const openNew = () => {
    setEditing(null);
    setForm(emptyForm);
    setFormOpen(true);
  };
  const openEdit = (item: ServiceOffering) => {
    setEditing(item);
    setForm({
      name: item.name,
      description: item.description,
      durationMinutes: item.durationMinutes,
      price: item.price,
    });
    setFormOpen(true);
  };
  const submit = (event: FormEvent) => {
    event.preventDefault();
    save.mutate({ id: editing?.id, data: form });
  };

  return <>
    <PageHeading
      eyebrow="RENDELŐI KATALÓGUS"
      title="Szolgáltatások"
      description="A rendelő által nyújtott szolgáltatások, időtartamok és díjak kezelése."
      action="Új szolgáltatás"
      onAction={openNew}
    />
    <Card className="table-card">
      <CardContent>
        <div className="table-toolbar">
          <div><strong>{query.data?.length ?? 0} szolgáltatás</strong><span> · árlista</span></div>
          <TextField
            size="small"
            placeholder="Keresés szolgáltatás alapján"
            value={search}
            onChange={event => setSearch(event.target.value)}
            InputProps={{ startAdornment: <SearchRoundedIcon className="search-icon" /> }}
          />
        </div>
        <FormControlLabel
          control={<Checkbox checked={includeInactive} onChange={event => setIncludeInactive(event.target.checked)} />}
          label="Inaktív szolgáltatások megjelenítése"
        />
        {query.isPending
          ? <Loading />
          : query.isError
            ? <ErrorState error={query.error} onRetry={() => query.refetch()} />
            : !visible?.length
              ? <EmptyState title={search ? 'Nincs találat' : 'Még nincs szolgáltatás'} description={search ? 'Módosítsd a keresést, és próbáld újra.' : 'Adj hozzá szolgáltatást a rendelő árlistájához.'} />
              : <div className="table-scroll">
                <table className="data-table">
                  <thead><tr><th>SZOLGÁLTATÁS</th><th>IDŐTARTAM</th><th>DÍJ</th><th>ÁLLAPOT</th><th /></tr></thead>
                  <tbody>{visible.map(item => <tr key={item.id}>
                    <td><div className="pet-cell"><div><strong>{item.name}</strong><span>{item.description}</span></div></div></td>
                    <td>{item.durationMinutes} perc</td>
                    <td>{new Intl.NumberFormat('hu-HU', { style: 'currency', currency: 'HUF', maximumFractionDigits: 0 }).format(item.price)}</td>
                    <td><span className={`active-pill ${item.isActive ? '' : 'inactive'}`}><i />{item.isActive ? 'Aktív' : 'Inaktív'}</span></td>
                    <td>
                      <Button size="small" onClick={() => openEdit(item)}>Szerkesztés</Button>
                      {item.isActive
                        ? <Button size="small" color="error" onClick={() => deactivate.mutate(item.id)} disabled={deactivate.isPending}>Deaktiválás</Button>
                        : <Button size="small" onClick={() => reactivate.mutate(item.id)} disabled={reactivate.isPending}>Újraaktiválás</Button>}
                    </td>
                  </tr>)}</tbody>
                </table>
              </div>}
      </CardContent>
    </Card>
    <Dialog open={formOpen} onClose={() => setFormOpen(false)} fullWidth maxWidth="sm">
      <form onSubmit={submit}>
        <DialogTitle>{editing ? 'Szolgáltatás szerkesztése' : 'Új szolgáltatás'}</DialogTitle>
        <DialogContent className="dialog-form">
          <TextField label="Megnevezés" value={form.name} onChange={event => setForm({ ...form, name: event.target.value })} required fullWidth autoFocus />
          <TextField label="Leírás" value={form.description} onChange={event => setForm({ ...form, description: event.target.value })} multiline minRows={2} fullWidth />
          <div className="form-two">
            <TextField label="Időtartam (perc)" type="number" value={form.durationMinutes} onChange={event => setForm({ ...form, durationMinutes: Number(event.target.value) })} inputProps={{ min: 1, max: 1440, step: 5 }} required fullWidth />
            <TextField label="Díj (Ft)" type="number" value={form.price} onChange={event => setForm({ ...form, price: Number(event.target.value) })} inputProps={{ min: 0, step: 100 }} required fullWidth />
          </div>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setFormOpen(false)}>Mégse</Button>
          <Button type="submit" variant="contained" disabled={save.isPending}>{save.isPending ? 'Mentés…' : 'Mentés'}</Button>
        </DialogActions>
      </form>
    </Dialog>
    <Snackbar open={Boolean(message)} autoHideDuration={5000} onClose={() => setMessage('')} message={message} />
  </>;
}
