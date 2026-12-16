import { useState, type FormEvent } from 'react';
import {
  Alert,
  Avatar,
  Button,
  Card,
  CardContent,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  MenuItem,
  Snackbar,
  TextField,
} from '@mui/material';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiService, errorMessage } from '../api';
import { EmptyState, ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';
import type { StaffUser } from '../types';

type StaffRole = 'Assistant' | 'Veterinarian';

export function StaffPage() {
  const client = useQueryClient();
  const query = useQuery({ queryKey: ['staff'], queryFn: apiService.staff });
  const [open, setOpen] = useState(false);
  const [selected, setSelected] = useState<StaffUser | null>(null);
  const [pendingDelete, setPendingDelete] = useState<StaffUser | null>(null);
  const [message, setMessage] = useState('');
  const [invitationUrl, setInvitationUrl] = useState('');
  const [form, setForm] = useState({
    firstName: '',
    lastName: '',
    email: '',
    role: 'Assistant' as StaffRole,
  });

  const invalidateStaff = () => client.invalidateQueries({ queryKey: ['staff'] });
  const invite = useMutation({
    mutationFn: apiService.inviteStaff,
    onSuccess: async result => {
      await invalidateStaff();
      setOpen(false);
      setInvitationUrl(result.invitationUrl ?? '');
      setMessage(result.invitationUrl
        ? 'Fejlesztői módban az e-mail-küldés nincs beállítva; a meghívó hivatkozása megjelenik.'
        : 'A dolgozói meghívót elküldtük.');
      setForm({ firstName: '', lastName: '', email: '', role: 'Assistant' });
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const resend = useMutation({
    mutationFn: apiService.resendStaffInvitation,
    onSuccess: result => {
      setInvitationUrl(result.invitationUrl ?? '');
      setMessage(result.invitationUrl
        ? 'A meghívó hivatkozása elkészült.'
        : 'A meghívót újraküldtük.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const updateRole = useMutation({
    mutationFn: ({ id, role }: { id: string; role: StaffRole }) => apiService.updateStaffRole(id, role),
    onSuccess: async () => {
      await invalidateStaff();
      setMessage('A munkatárs szerepköre frissült.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const deactivate = useMutation({
    mutationFn: apiService.deactivateStaff,
    onSuccess: async () => {
      await invalidateStaff();
      setSelected(null);
      setMessage('A fiók deaktiválva.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const reactivate = useMutation({
    mutationFn: apiService.reactivateStaff,
    onSuccess: async () => {
      await invalidateStaff();
      setMessage('A fiók újraaktiválva.');
    },
    onError: error => setMessage(errorMessage(error)),
  });
  const deleteStaff = useMutation({
    mutationFn: apiService.deleteStaff,
    onSuccess: async () => {
      await invalidateStaff();
      setPendingDelete(null);
      setMessage('A felhasználói fiók véglegesen törölve.');
    },
    onError: error => setMessage(errorMessage(error)),
  });

  const submitInvitation = (event: FormEvent) => {
    event.preventDefault();
    invite.mutate(form);
  };

  return <>
    <PageHeading
      eyebrow="RENDELŐI CSAPAT"
      title="Munkatársak"
      description="Állatorvosi és asszisztensi hozzáférések meghívása és kezelése."
      action="Munkatárs meghívása"
      onAction={() => setOpen(true)}
    />
    <Card className="table-card">
      <CardContent>
        <div className="table-toolbar">
          <div><strong>{query.data?.length ?? 0} fiók</strong><span> · adminisztrátori kezelés</span></div>
        </div>
        {query.isPending
          ? <Loading />
          : query.isError
            ? <ErrorState error={query.error} onRetry={() => query.refetch()} />
            : !query.data?.length
              ? <EmptyState title="Még nincs munkatárs" description="Hívj meg egy asszisztenst vagy állatorvost a rendszerbe." />
              : <div className="table-scroll">
                <table className="data-table">
                  <thead><tr><th>MUNKATÁRS</th><th>E-MAIL</th><th>SZEREPKÖR</th><th>FIÓK ÁLLAPOTA</th><th /></tr></thead>
                  <tbody>{query.data.map((staff, index) => {
                    const isAdmin = staff.roles.includes('Admin');
                    const role = staff.roles.includes('Veterinarian') ? 'Veterinarian' : 'Assistant';
                    return <tr key={staff.id}>
                      <td><div className="pet-cell">
                        <Avatar className={`owner-avatar owner-${index % 4}`}>{staff.firstName[0]}{staff.lastName[0]}</Avatar>
                        <div><strong>{staff.firstName} {staff.lastName}</strong><span>{isAdmin ? 'Rendszergazda' : 'Rendelői csapattag'}</span></div>
                      </div></td>
                      <td>{staff.email}</td>
                      <td>{isAdmin
                        ? 'Adminisztrátor'
                        : <TextField
                          select
                          size="small"
                          value={role}
                          onChange={event => updateRole.mutate({ id: staff.id, role: event.target.value as StaffRole })}
                          aria-label={`${staff.firstName} ${staff.lastName} szerepköre`}
                        >
                          <MenuItem value="Assistant">Asszisztens</MenuItem>
                          <MenuItem value="Veterinarian">Állatorvos</MenuItem>
                        </TextField>}
                      </td>
                      <td><span className={`active-pill ${staff.isActive && staff.emailConfirmed ? '' : 'inactive'}`}>
                        <i />{!staff.isActive ? 'Deaktiválva' : staff.emailConfirmed ? 'Aktív' : 'Meghívó elküldve'}
                      </span></td>
                      <td>{!isAdmin && <>
                        {staff.isActive && !staff.emailConfirmed && <Button size="small" onClick={() => resend.mutate(staff.id)} disabled={resend.isPending}>Meghívó újraküldése</Button>}
                        {staff.isActive && <Button size="small" color="error" onClick={() => setSelected(staff)}>
                          {staff.emailConfirmed ? 'Deaktiválás' : 'Meghívó visszavonása'}
                        </Button>}
                        {!staff.isActive && <>
                          <Button size="small" onClick={() => reactivate.mutate(staff.id)} disabled={reactivate.isPending}>Újraaktiválás</Button>
                          <Button size="small" color="error" onClick={() => setPendingDelete(staff)}>Végleges törlés</Button>
                        </>}
                      </>}</td>
                    </tr>;
                  })}</tbody>
                </table>
              </div>}
      </CardContent>
    </Card>

    <Dialog open={open} onClose={() => setOpen(false)} fullWidth maxWidth="sm">
      <form onSubmit={submitInvitation}>
        <DialogTitle>Új munkatárs meghívása</DialogTitle>
        <DialogContent className="dialog-form">
          <p className="panel-subtitle">A munkatárs e-mailben kapja meg a fiók aktiválásához szükséges hivatkozást. Jelszót nem kell megadnod.</p>
          <div className="form-two">
            <TextField label="Keresztnév" value={form.firstName} onChange={event => setForm({ ...form, firstName: event.target.value })} required fullWidth />
            <TextField label="Vezetéknév" value={form.lastName} onChange={event => setForm({ ...form, lastName: event.target.value })} required fullWidth />
          </div>
          <TextField label="E-mail cím" type="email" value={form.email} onChange={event => setForm({ ...form, email: event.target.value })} required fullWidth />
          <TextField select label="Szerepkör" value={form.role} onChange={event => setForm({ ...form, role: event.target.value as StaffRole })} fullWidth>
            <MenuItem value="Assistant">Asszisztens</MenuItem>
            <MenuItem value="Veterinarian">Állatorvos</MenuItem>
          </TextField>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpen(false)}>Mégse</Button>
          <Button type="submit" variant="contained" disabled={invite.isPending}>{invite.isPending ? 'Meghívó küldése…' : 'Meghívás elküldése'}</Button>
        </DialogActions>
      </form>
    </Dialog>

    <Dialog open={Boolean(invitationUrl)} onClose={() => setInvitationUrl('')} maxWidth="sm" fullWidth>
      <DialogTitle>Fejlesztői meghívó hivatkozás</DialogTitle>
      <DialogContent className="dialog-form">
        <Alert severity="info">Fejlesztői módban nincs beállítva e-mail-küldés. Másold ki ezt a hivatkozást, és küldd el a meghívottnak.</Alert>
        <TextField label="Meghívó hivatkozása" value={invitationUrl} InputProps={{ readOnly: true }} onFocus={event => event.target.select()} fullWidth />
        <Button component="a" href={invitationUrl} target="_blank" rel="noreferrer" variant="outlined">Meghívó megnyitása</Button>
      </DialogContent>
      <DialogActions><Button onClick={() => setInvitationUrl('')}>Bezárás</Button></DialogActions>
    </Dialog>

    <Dialog open={Boolean(selected)} onClose={() => setSelected(null)} maxWidth="xs" fullWidth>
      <DialogTitle>{selected?.emailConfirmed ? 'Fiók deaktiválása?' : 'Meghívó visszavonása?'}</DialogTitle>
      <DialogContent><p className="panel-subtitle">{selected?.firstName} {selected?.lastName} nem fog tudni belépni. A korábbi nyilvántartási adatok megmaradnak.</p></DialogContent>
      <DialogActions>
        <Button onClick={() => setSelected(null)}>Mégse</Button>
        <Button color="error" variant="contained" onClick={() => selected && deactivate.mutate(selected.id)} disabled={deactivate.isPending}>
          {deactivate.isPending ? 'Deaktiválás…' : selected?.emailConfirmed ? 'Fiók deaktiválása' : 'Meghívó visszavonása'}
        </Button>
      </DialogActions>
    </Dialog>

    <Dialog open={Boolean(pendingDelete)} onClose={() => setPendingDelete(null)} maxWidth="xs" fullWidth>
      <DialogTitle>Felhasználó végleges törlése?</DialogTitle>
      <DialogContent><p className="panel-subtitle">{pendingDelete?.firstName} {pendingDelete?.lastName} fiókja véglegesen törlődik. Ha korábbi időpont vagy egészségügyi adat kapcsolódik hozzá, a rendszer megakadályozza a törlést.</p></DialogContent>
      <DialogActions>
        <Button onClick={() => setPendingDelete(null)}>Mégse</Button>
        <Button color="error" variant="contained" onClick={() => pendingDelete && deleteStaff.mutate(pendingDelete.id)} disabled={deleteStaff.isPending}>
          {deleteStaff.isPending ? 'Törlés…' : 'Végleges törlés'}
        </Button>
      </DialogActions>
    </Dialog>
    <Snackbar open={Boolean(message)} autoHideDuration={5000} onClose={() => setMessage('')} message={message} />
  </>;
}
