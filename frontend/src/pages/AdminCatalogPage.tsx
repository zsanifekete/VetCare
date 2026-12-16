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
  MenuItem,
  Snackbar,
  TextField,
} from '@mui/material';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiService, errorMessage } from '../api';
import { EmptyState, ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';

export function AdminCatalogPage() {
  const client = useQueryClient();
  const [includeInactive, setIncludeInactive] = useState(false);
  const [speciesDialog, setSpeciesDialog] = useState(false);
  const [breedDialog, setBreedDialog] = useState(false);
  const [speciesName, setSpeciesName] = useState('');
  const [breedName, setBreedName] = useState('');
  const [breedSpeciesId, setBreedSpeciesId] = useState('');
  const [message, setMessage] = useState('');
  const species = useQuery({
    queryKey: ['species', includeInactive],
    queryFn: () => apiService.species(includeInactive),
  });
  const breeds = useQuery({
    queryKey: ['breeds', includeInactive],
    queryFn: () => apiService.breeds(undefined, includeInactive),
  });
  const refresh = async () => {
    await client.invalidateQueries({ queryKey: ['species'] });
    await client.invalidateQueries({ queryKey: ['breeds'] });
  };
  const createSpecies = useMutation({
    mutationFn: apiService.createSpecies,
    onSuccess: async () => { await refresh(); setSpeciesDialog(false); setSpeciesName(''); setMessage('A faj hozzáadva.'); },
    onError: error => setMessage(errorMessage(error)),
  });
  const createBreed = useMutation({
    mutationFn: ({ speciesId, name }: { speciesId: string; name: string }) => apiService.createBreed(speciesId, name),
    onSuccess: async () => { await refresh(); setBreedDialog(false); setBreedName(''); setBreedSpeciesId(''); setMessage('A fajta hozzáadva.'); },
    onError: error => setMessage(errorMessage(error)),
  });
  const deactivateSpecies = useMutation({
    mutationFn: apiService.deactivateSpecies,
    onSuccess: async () => { await refresh(); setMessage('A faj inaktív lett.'); },
    onError: error => setMessage(errorMessage(error)),
  });
  const reactivateSpecies = useMutation({
    mutationFn: apiService.reactivateSpecies,
    onSuccess: async () => { await refresh(); setMessage('A faj újraaktiválva.'); },
    onError: error => setMessage(errorMessage(error)),
  });
  const deactivateBreed = useMutation({
    mutationFn: apiService.deactivateBreed,
    onSuccess: async () => { await refresh(); setMessage('A fajta inaktív lett.'); },
    onError: error => setMessage(errorMessage(error)),
  });
  const reactivateBreed = useMutation({
    mutationFn: apiService.reactivateBreed,
    onSuccess: async () => { await refresh(); setMessage('A fajta újraaktiválva.'); },
    onError: error => setMessage(errorMessage(error)),
  });

  const breedRows = useMemo(() => breeds.data?.map(breed => ({
    ...breed,
    speciesName: species.data?.find(item => item.id === breed.speciesId)?.name ?? '—',
  })), [breeds.data, species.data]);

  const submitSpecies = (event: FormEvent) => {
    event.preventDefault();
    createSpecies.mutate(speciesName);
  };
  const submitBreed = (event: FormEvent) => {
    event.preventDefault();
    createBreed.mutate({ speciesId: breedSpeciesId, name: breedName });
  };

  return <>
    <PageHeading
      eyebrow="RENDELŐI TÖRZSADATOK"
      title="Fajok és fajták"
      description="A kisállat-adatlapokon választható fajok és fajták kezelése."
      action="Új faj"
      onAction={() => setSpeciesDialog(true)}
    />
    <FormControlLabel
      control={<Checkbox checked={includeInactive} onChange={event => setIncludeInactive(event.target.checked)} />}
      label="Inaktív törzsadatok megjelenítése"
    />
    <div className="dashboard-grid">
      <Card className="table-card"><CardContent>
        <div className="panel-heading">
          <div><span className="eyebrow">FAJOK</span><h2>Fajok</h2></div>
          <Button onClick={() => setBreedDialog(true)} disabled={!species.data?.some(item => item.isActive)}>Új fajta</Button>
        </div>
        {species.isPending
          ? <Loading />
          : species.isError
            ? <ErrorState error={species.error} onRetry={() => species.refetch()} />
            : !species.data?.length
              ? <EmptyState title="Nincs faj rögzítve" description="Adj hozzá legalább egy fajt." />
              : <div className="table-scroll"><table className="data-table">
                <thead><tr><th>FAJ</th><th>ÁLLAPOT</th><th /></tr></thead>
                <tbody>{species.data.map(item => <tr key={item.id}>
                  <td><strong>{item.name}</strong></td>
                  <td><span className={`active-pill ${item.isActive ? '' : 'inactive'}`}><i />{item.isActive ? 'Aktív' : 'Inaktív'}</span></td>
                  <td>{item.isActive
                    ? <Button size="small" color="error" onClick={() => deactivateSpecies.mutate(item.id)} disabled={deactivateSpecies.isPending}>Deaktiválás</Button>
                    : <Button size="small" onClick={() => reactivateSpecies.mutate(item.id)} disabled={reactivateSpecies.isPending}>Újraaktiválás</Button>}</td>
                </tr>)}</tbody>
              </table></div>}
      </CardContent></Card>
      <Card className="table-card"><CardContent>
        <div className="panel-heading"><div><span className="eyebrow">FAJTÁK</span><h2>Fajták</h2></div></div>
        {breeds.isPending || species.isPending
          ? <Loading />
          : breeds.isError
            ? <ErrorState error={breeds.error} onRetry={() => breeds.refetch()} />
            : species.isError
              ? <ErrorState error={species.error} onRetry={() => species.refetch()} />
              : !breedRows?.length
                ? <EmptyState title="Nincs fajta rögzítve" description="Adj hozzá fajtát egy aktív fajhoz." />
                : <div className="table-scroll"><table className="data-table">
                  <thead><tr><th>FAJTA</th><th>FAJ</th><th>ÁLLAPOT</th><th /></tr></thead>
                  <tbody>{breedRows.map(item => <tr key={item.id}>
                    <td><strong>{item.name}</strong></td><td>{item.speciesName}</td>
                    <td><span className={`active-pill ${item.isActive ? '' : 'inactive'}`}><i />{item.isActive ? 'Aktív' : 'Inaktív'}</span></td>
                    <td>{item.isActive
                      ? <Button size="small" color="error" onClick={() => deactivateBreed.mutate(item.id)} disabled={deactivateBreed.isPending}>Deaktiválás</Button>
                      : <Button size="small" onClick={() => reactivateBreed.mutate(item.id)} disabled={reactivateBreed.isPending}>Újraaktiválás</Button>}</td>
                  </tr>)}</tbody>
                </table></div>}
      </CardContent></Card>
    </div>
    <Dialog open={speciesDialog} onClose={() => setSpeciesDialog(false)} fullWidth maxWidth="xs">
      <form onSubmit={submitSpecies}>
        <DialogTitle>Új faj hozzáadása</DialogTitle>
        <DialogContent className="dialog-form"><TextField label="Faj neve" value={speciesName} onChange={event => setSpeciesName(event.target.value)} required fullWidth autoFocus /></DialogContent>
        <DialogActions><Button onClick={() => setSpeciesDialog(false)}>Mégse</Button><Button type="submit" variant="contained" disabled={createSpecies.isPending}>Mentés</Button></DialogActions>
      </form>
    </Dialog>
    <Dialog open={breedDialog} onClose={() => setBreedDialog(false)} fullWidth maxWidth="xs">
      <form onSubmit={submitBreed}>
        <DialogTitle>Új fajta hozzáadása</DialogTitle>
        <DialogContent className="dialog-form">
          <TextField select label="Faj" value={breedSpeciesId} onChange={event => setBreedSpeciesId(event.target.value)} required fullWidth>
            {species.data?.filter(item => item.isActive).map(item => <MenuItem key={item.id} value={item.id}>{item.name}</MenuItem>)}
          </TextField>
          <TextField label="Fajta neve" value={breedName} onChange={event => setBreedName(event.target.value)} required fullWidth />
        </DialogContent>
        <DialogActions><Button onClick={() => setBreedDialog(false)}>Mégse</Button><Button type="submit" variant="contained" disabled={createBreed.isPending || !breedSpeciesId}>Mentés</Button></DialogActions>
      </form>
    </Dialog>
    <Snackbar open={Boolean(message)} autoHideDuration={5000} onClose={() => setMessage('')} message={message} />
  </>;
}
