import { useMemo, useState } from 'react';
import { Avatar, Button, Card, CardContent, Dialog, DialogActions, DialogContent, DialogTitle, Snackbar, TextField } from '@mui/material';
import SearchRoundedIcon from '@mui/icons-material/SearchRounded';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiService, errorMessage } from '../api';
import { ErrorState, Loading, EmptyState } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';
import { useAuth } from '../auth';
import type { Owner } from '../types';

const emptyForm = { firstName: '', lastName: '', email: '', phoneNumber: '' };

export function OwnersPage() {
  const { user } = useAuth();
  const isAdmin = user?.roles.includes('Admin') ?? false;
  const client = useQueryClient();
  const query = useQuery({ queryKey: ['owners'], queryFn: apiService.owners });
  const [search, setSearch] = useState('');
  const [selected, setSelected] = useState<Owner | null>(null);
  const [inviteOpen, setInviteOpen] = useState(false);
  const [form, setForm] = useState(emptyForm);
  const [message, setMessage] = useState('');
  const [actionOwner, setActionOwner] = useState<Owner | null>(null);
  const invite = useMutation({
    mutationFn: apiService.inviteOwner,
    onSuccess: async () => {
      await client.invalidateQueries({ queryKey: ['owners'] });
      setInviteOpen(false);
      setForm(emptyForm);
      setMessage('A gazdi meghívóját elküldtük.');
    },
    onError: (error) => setMessage(errorMessage(error)),
  });
  const visible = useMemo(() => query.data?.filter((owner) =>
    `${owner.firstName} ${owner.lastName} ${owner.email} ${owner.phoneNumber ?? ''}`
      .toLowerCase().includes(search.toLowerCase())), [query.data, search]);
  const deactivate = useMutation({
    mutationFn: apiService.deactivateOwner,
    onSuccess: async () => { await client.invalidateQueries({ queryKey: ['owners'] }); setActionOwner(null); setMessage('A gazdi fiókja deaktiválva.'); },
    onError: (error) => setMessage(errorMessage(error)),
  });
  const deleteOwner = useMutation({
    mutationFn: apiService.deleteOwner,
    onSuccess: async () => { await client.invalidateQueries({ queryKey: ['owners'] }); setActionOwner(null); setMessage('A gazdi felhasználói fiókja véglegesen törölve.'); },
    onError: (error) => setMessage(errorMessage(error)),
  });
  const reactivateOwner = useMutation({
    mutationFn: apiService.reactivateOwner,
    onSuccess: async () => { await client.invalidateQueries({ queryKey: ['owners'] }); setMessage('A gazdi fiókja újraaktiválva.'); },
    onError: (error) => setMessage(errorMessage(error)),
  });

  return <>
    <PageHeading eyebrow="KAPCSOLATOK" title="Gazdik" description="A rendelőhöz tartozó gazdik és kisállataik kezelése." action="Gazdi meghívása" onAction={() => setInviteOpen(true)} />
    <Card className="table-card"><CardContent>
      <div className="table-toolbar"><div><strong>{query.data?.length ?? 0} gazdi</strong><span> · ügyfél-nyilvántartás</span></div><TextField size="small" placeholder="Keresés név vagy e-mail alapján" value={search} onChange={(event) => setSearch(event.target.value)} InputProps={{ startAdornment: <SearchRoundedIcon className="search-icon" /> }} /></div>
      {query.isPending ? <Loading /> : query.isError ? <ErrorState error={query.error} onRetry={() => query.refetch()} /> : !visible?.length ? <EmptyState title={search ? 'Nincs találat' : 'Még nincs gazdi a nyilvántartásban'} description={search ? 'Módosítsd a keresést, és próbáld újra.' : 'Hívj meg egy gazdit. A meghívóban biztonságos hivatkozást küldünk a fiók aktiválásához.'} /> :
        <div className="table-scroll"><table className="data-table"><thead><tr><th>GAZDI</th><th>E-MAIL</th><th>TELEFON</th><th>KISÁLLATOK</th><th>FIÓK ÁLLAPOTA</th><th /></tr></thead><tbody>
          {visible.map((owner, index) => <tr key={owner.id}><td><div className="pet-cell"><Avatar className={`owner-avatar owner-${index % 4}`}>{owner.firstName[0]}{owner.lastName[0]}</Avatar><div><strong>{owner.firstName} {owner.lastName}</strong><span>Ügyfélfiók</span></div></div></td><td>{owner.email}</td><td>{owner.phoneNumber || '—'}</td><td><span className="count-pill">🐾 {owner.petCount ?? 0}</span></td><td><span className={`active-pill ${owner.isActive && owner.emailConfirmed ? '' : 'inactive'}`}><i />{!owner.isActive ? 'Deaktiválva' : owner.emailConfirmed ? 'Aktív' : 'Meghívó elküldve'}</span></td><td><Button size="small" className="row-link" onClick={() => setSelected(owner)}>Részletek</Button>{isAdmin && owner.isActive && <Button size="small" color="error" onClick={() => setActionOwner(owner)}>Deaktiválás</Button>}{isAdmin && !owner.isActive && <><Button size="small" onClick={() => reactivateOwner.mutate(owner.id)} disabled={reactivateOwner.isPending}>Újraaktiválás</Button><Button size="small" color="error" onClick={() => setActionOwner(owner)}>Végleges törlés</Button></>}</td></tr>)}
        </tbody></table></div>}
    </CardContent></Card>

    <Dialog open={inviteOpen} onClose={() => setInviteOpen(false)} fullWidth maxWidth="sm"><form onSubmit={(event) => { event.preventDefault(); invite.mutate({ ...form, phoneNumber: form.phoneNumber || undefined }); }}>
      <DialogTitle>Gazdi meghívása</DialogTitle><DialogContent className="dialog-form"><p className="panel-subtitle">A gazdi e-mailben kap egy egyszer használatos hivatkozást a fiókja aktiválásához és a jelszó beállításához.</p>
        <div className="form-two"><TextField label="Keresztnév" value={form.firstName} onChange={(event) => setForm({ ...form, firstName: event.target.value })} required fullWidth autoFocus /><TextField label="Vezetéknév" value={form.lastName} onChange={(event) => setForm({ ...form, lastName: event.target.value })} required fullWidth /></div>
        <TextField label="E-mail cím" type="email" value={form.email} onChange={(event) => setForm({ ...form, email: event.target.value })} required fullWidth />
        <TextField label="Telefonszám (nem kötelező)" value={form.phoneNumber} onChange={(event) => setForm({ ...form, phoneNumber: event.target.value })} fullWidth />
      </DialogContent><DialogActions><Button onClick={() => setInviteOpen(false)}>Mégse</Button><Button type="submit" variant="contained" disabled={invite.isPending}>{invite.isPending ? 'Meghívó küldése…' : 'Meghívó küldése'}</Button></DialogActions>
    </form></Dialog>

    <Dialog open={Boolean(selected)} onClose={() => setSelected(null)} maxWidth="xs" fullWidth><DialogTitle>Gazdi adatai</DialogTitle><DialogContent>{selected && <div className="owner-detail"><Avatar className="owner-avatar owner-0 owner-large">{selected.firstName[0]}{selected.lastName[0]}</Avatar><h2>{selected.firstName} {selected.lastName}</h2><p>{selected.email}</p><div className="detail-facts"><span>Telefonszám</span><strong>{selected.phoneNumber || 'Nincs megadva'}</strong><span>Kisállatok</span><strong>{selected.petCount ?? 0}</strong><span>Fiók állapota</span><strong>{!selected.isActive ? 'Deaktiválva' : selected.emailConfirmed ? 'Aktív' : 'Meghívó elküldve'}</strong></div></div>}</DialogContent><DialogActions><Button onClick={() => setSelected(null)}>Bezárás</Button></DialogActions></Dialog>

    <Dialog open={Boolean(actionOwner)} onClose={() => setActionOwner(null)} maxWidth="xs" fullWidth><DialogTitle>{actionOwner?.isActive ? 'Gazdi fiók deaktiválása?' : 'Gazdi fiók végleges törlése?'}</DialogTitle><DialogContent><p className="panel-subtitle">{actionOwner?.isActive ? 'A gazdi nem fog tudni belépni. A kisállatok és korábbi előzmények megmaradnak.' : 'A fiók véglegesen törlődik, és nem lehet visszaállítani. Kisállat-adatlaphoz vagy előzményhez kapcsolódó fiók törlését a rendszer megakadályozza.'}</p></DialogContent><DialogActions><Button onClick={() => setActionOwner(null)}>Mégse</Button>{actionOwner?.isActive ? <Button color="error" variant="contained" onClick={() => actionOwner && deactivate.mutate(actionOwner.id)} disabled={deactivate.isPending}>{deactivate.isPending ? 'Deaktiválás…' : 'Fiók deaktiválása'}</Button> : <Button color="error" variant="contained" onClick={() => actionOwner && deleteOwner.mutate(actionOwner.id)} disabled={deleteOwner.isPending}>{deleteOwner.isPending ? 'Törlés…' : 'Végleges törlés'}</Button>}</DialogActions></Dialog>
    <Snackbar open={Boolean(message)} autoHideDuration={5000} onClose={() => setMessage('')} message={message} />
  </>;
}
