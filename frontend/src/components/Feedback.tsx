import { Alert, Box, Button, CircularProgress } from '@mui/material';
import RefreshRoundedIcon from '@mui/icons-material/RefreshRounded';
import { errorMessage } from '../api';
export function Loading(){return <Box className="loading"><CircularProgress size={26}/><span>Betöltés…</span></Box>;}
export function ErrorState({error,onRetry}:{error:unknown;onRetry?:()=>void}){return <Alert severity="error" action={onRetry?<Button color="inherit" size="small" startIcon={<RefreshRoundedIcon/>} onClick={onRetry}>Újra</Button>:undefined}>{errorMessage(error)}</Alert>;}
export function EmptyState({title='Nincs még megjeleníthető adat',description='A rögzített adatok itt fognak megjelenni.'}:{title?:string;description?:string}){return <div className="empty-state"><span className="empty-orb">✦</span><strong>{title}</strong><span>{description}</span></div>;}
