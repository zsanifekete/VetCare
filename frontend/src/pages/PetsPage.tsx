import { useMemo, useState, type FormEvent } from 'react';
import {
  Avatar,
  Button,
  Card,
  CardContent,
  Checkbox,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControlLabel,
  MenuItem,
  Snackbar,
  TextField,
} from '@mui/material';
import SearchRoundedIcon from '@mui/icons-material/SearchRounded';
import { Link } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiService, errorMessage } from '../api';
import { useAuth } from '../auth';
import { EmptyState, ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';
import type { Pet, PetInput } from '../types';

const genderName = ['Hím', 'Nőstény', 'Ismeretlen'];
const emptyForm: PetInput = { name: '', speciesId: '', gender: 2 };

export function PetsPage() {
  const { user } = useAuth();
  const client = useQueryClient();
  const role = user?.roles[0];
  const isAdmin = user?.roles.includes('Admin') ?? false;
  const canAssignOwner = isAdmin || role === 'Assistant';
  const canCreate = canAssignOwner || role === 'PetOwner';
  const [includeInactive, setIncludeInactive] = useState(false);
  const pets = useQuery({
    queryKey: ['pets', includeInactive],
    queryFn: () => apiService.pets(includeInactive),
  });
  const species = useQuery({ queryKey: ['species'], queryFn: () => apiService.species() });
  const owners = useQuery({
    queryKey: ['owners'],
    queryFn: apiService.owners,
    enabled: canAssignOwner,
  });
  const [search, setSearch] = useState('');
  const [open, setOpen] = useState(false);
  const [editingPet, setEditingPet] = useState<Pet | null>(null);
  const [deactivatingPet, setDeactivatingPet] = useState<Pet | null>(null);
  const [message, setMessage] = useState('');
  const [form, setForm] = useState<PetInput>(emptyForm);
  const breeds = useQuery({
    queryKey: ['breeds', form.speciesId],
    queryFn: () => apiService.breeds(form.speciesId),
    enabled: Boolean(form.speciesId),
  });
  const save = useMutation({
    mutationFn: ({ id, data }: { id?: string; data: PetInput }) =>
      id ? apiService.updatePet(id, data) : apiService.createPet(data),
    onSuccess: async () => {
      await client.invalidateQueries({ queryKey: ['pets'] });
      setOpen(false);
      setEditingPet(null);
      setForm(emptyForm);
      setMessage(editingPet ? 'A kisállat adatlapja frissült.' : 'A kisállat adatlapja elkészült.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const deactivate = useMutation({
    mutationFn: apiService.deactivatePet,
    onSuccess: async () => {
      await client.invalidateQueries({ queryKey: ['pets'] });
      setDeactivatingPet(null);
      setMessage('A kisállat inaktív állapotba került.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const reactivate = useMutation({
    mutationFn: apiService.reactivatePet,
    onSuccess: async () => {
      await client.invalidateQueries({ queryKey: ['pets'] });
      setMessage('A kisállat adatlapja újraaktiválva.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const visible = useMemo(() => pets.data?.filter(pet =>
    `${pet.name} ${pet.speciesName} ${pet.breedName ?? ''} ${pet.microchipNumber ?? ''}`
      .toLowerCase()
      .includes(search.toLowerCase()),
  ), [pets.data, search]);

  const openNewPet = () => {
    setEditingPet(null);
    setForm(emptyForm);
    setOpen(true);
  };
  const openEditPet = (pet: Pet) => {
    setEditingPet(pet);
    setForm({
      name: pet.name,
      speciesId: pet.speciesId,
      breedId: pet.breedId ?? null,
      gender: pet.gender,
      dateOfBirth: pet.dateOfBirth ?? null,
      weight: pet.weight ?? null,
      color: pet.color ?? null,
      microchipNumber: pet.microchipNumber ?? null,
      ownerId: pet.ownerId,
    });
    setOpen(true);
  };
  const submit = (event: FormEvent) => {
    event.preventDefault();
    const data = {
      ...form,
      breedId: form.breedId || null,
      ownerId: canAssignOwner ? form.ownerId : undefined,
    };
    save.mutate({ id: editingPet?.id, data });
  };

  return <>
    <PageHeading
      eyebrow="NYILVÁNTARTÁS"
      title="Kisállatok"
      description="Minden kis páciens adatlapja, egy átlátható helyen."
      action={canCreate ? 'Új kisállat' : undefined}
      onAction={openNewPet}
    />
    <Card className="table-card">
      <CardContent>
        <div className="table-toolbar">
          <div><strong>{pets.data?.length ?? 0} kisállat</strong><span> · {includeInactive ? 'teljes nyilvántartás' : 'aktív nyilvántartás'}</span></div>
          <TextField
            size="small"
            placeholder="Keresés név vagy chip alapján"
            value={search}
            onChange={event => setSearch(event.target.value)}
            InputProps={{ startAdornment: <SearchRoundedIcon className="search-icon" /> }}
          />
        </div>
        {isAdmin && <FormControlLabel
          control={<Checkbox checked={includeInactive} onChange={event => setIncludeInactive(event.target.checked)} />}
          label="Inaktív kisállatok megjelenítése"
        />}
        {pets.isPending || species.isPending
          ? <Loading />
          : pets.isError
            ? <ErrorState error={pets.error} onRetry={() => pets.refetch()} />
            : species.isError
              ? <ErrorState error={species.error} onRetry={() => species.refetch()} />
              : !visible?.length
                ? <EmptyState title={search ? 'Nincs találat' : 'Még nincs rögzített kisállat'} description={search ? 'Próbálj más keresőkifejezést.' : 'Az új kisállatokat itt fogod megtalálni.'} />
                : <div className="table-scroll">
                  <table className="data-table">
                    <thead><tr><th>KISÁLLAT</th><th>FAJTA</th><th>NEM</th><th>SZÜLETÉSI DÁTUM</th><th>MIKROCHIP</th><th>ÁLLAPOT</th><th /></tr></thead>
                    <tbody>{visible.map((pet, index) => <tr key={pet.id}>
                      <td><div className="pet-cell">
                        <Avatar className={`pet-avatar pet-${index % 4}`}>{['🐕', '🐈', '🐇', '🐾'][index % 4]}</Avatar>
                        <div><strong>{pet.name}</strong><span>{pet.color || 'Adatlap megtekintése'}</span></div>
                      </div></td>
                      <td>{pet.breedName || pet.speciesName}</td>
                      <td>{genderName[pet.gender] ?? 'Ismeretlen'}</td>
                      <td>{pet.dateOfBirth ? new Intl.DateTimeFormat('hu-HU').format(new Date(pet.dateOfBirth)) : '—'}</td>
                      <td>{pet.microchipNumber || '—'}</td>
                      <td><span className={`active-pill ${pet.isActive ? '' : 'inactive'}`}><i />{pet.isActive ? 'Aktív' : 'Inaktív'}</span></td>
                      <td>
                        <Button component={Link} to={`/kisallatok/${pet.id}`} size="small" className="row-link">Adatlap</Button>
                        {isAdmin && <Button size="small" onClick={() => openEditPet(pet)}>Szerkesztés</Button>}
                        {isAdmin && pet.isActive && <Button size="small" color="error" onClick={() => setDeactivatingPet(pet)}>Deaktiválás</Button>}
                        {isAdmin && !pet.isActive && <Button size="small" onClick={() => reactivate.mutate(pet.id)} disabled={reactivate.isPending}>Újraaktiválás</Button>}
                      </td>
                    </tr>)}</tbody>
                  </table>
                </div>}
      </CardContent>
    </Card>

    <Dialog open={open} onClose={() => setOpen(false)} fullWidth maxWidth="sm">
      <form onSubmit={submit}>
        <DialogTitle>{editingPet ? 'Kisállat adatlapjának szerkesztése' : 'Új kisállat rögzítése'}</DialogTitle>
        <DialogContent className="dialog-form">
          <TextField label="Kisállat neve" value={form.name} onChange={event => setForm({ ...form, name: event.target.value })} required fullWidth autoFocus />
          <TextField select label="Faj" value={form.speciesId} onChange={event => setForm({ ...form, speciesId: event.target.value, breedId: '' })} required fullWidth>
            {species.data?.filter(item => item.isActive).map(item => <MenuItem key={item.id} value={item.id}>{item.name}</MenuItem>)}
          </TextField>
          <TextField select label="Fajta" value={form.breedId ?? ''} onChange={event => setForm({ ...form, breedId: event.target.value || null })} fullWidth>
            <MenuItem value="">Nincs megadva</MenuItem>
            {breeds.data?.filter(item => item.isActive).map(item => <MenuItem key={item.id} value={item.id}>{item.name}</MenuItem>)}
          </TextField>
          <TextField select label="Neme" value={form.gender} onChange={event => setForm({ ...form, gender: Number(event.target.value) })} fullWidth>
            <MenuItem value={0}>Hím</MenuItem><MenuItem value={1}>Nőstény</MenuItem><MenuItem value={2}>Ismeretlen</MenuItem>
          </TextField>
          <div className="form-two">
            <TextField label="Születési dátum" type="date" value={form.dateOfBirth ?? ''} onChange={event => setForm({ ...form, dateOfBirth: event.target.value || null })} InputLabelProps={{ shrink: true }} fullWidth />
            <TextField label="Testsúly (kg)" type="number" value={form.weight ?? ''} onChange={event => setForm({ ...form, weight: event.target.value ? Number(event.target.value) : null })} inputProps={{ min: 0, step: 0.1 }} fullWidth />
          </div>
          <div className="form-two">
            <TextField label="Szőrzet / szín" value={form.color ?? ''} onChange={event => setForm({ ...form, color: event.target.value || null })} fullWidth />
            <TextField label="Mikrochip száma" value={form.microchipNumber ?? ''} onChange={event => setForm({ ...form, microchipNumber: event.target.value || null })} fullWidth />
          </div>
          {canAssignOwner && <TextField select label="Gazdi" value={form.ownerId ?? ''} onChange={event => setForm({ ...form, ownerId: event.target.value })} required fullWidth>
            {owners.data?.filter(owner => owner.isActive || owner.id === form.ownerId).map(owner =>
              <MenuItem key={owner.id} value={owner.id}>{owner.firstName} {owner.lastName} · {owner.email}</MenuItem>,
            )}
          </TextField>}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpen(false)}>Mégse</Button>
          <Button type="submit" variant="contained" disabled={save.isPending || !form.speciesId}>
            {save.isPending ? 'Mentés…' : 'Kisállat mentése'}
          </Button>
        </DialogActions>
      </form>
    </Dialog>

    <Dialog open={Boolean(deactivatingPet)} onClose={() => setDeactivatingPet(null)} maxWidth="xs" fullWidth>
      <DialogTitle>Kisállat deaktiválása?</DialogTitle>
      <DialogContent><p className="panel-subtitle">{deactivatingPet?.name} inaktív lesz, de korábbi adatai megmaradnak, és később újraaktiválható.</p></DialogContent>
      <DialogActions>
        <Button onClick={() => setDeactivatingPet(null)}>Mégse</Button>
        <Button color="error" variant="contained" onClick={() => deactivatingPet && deactivate.mutate(deactivatingPet.id)} disabled={deactivate.isPending}>
          {deactivate.isPending ? 'Deaktiválás…' : 'Deaktiválás'}
        </Button>
      </DialogActions>
    </Dialog>
    <Snackbar open={Boolean(message)} autoHideDuration={5000} onClose={() => setMessage('')} message={message} />
  </>;
}
