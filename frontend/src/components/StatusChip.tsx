import { Chip } from '@mui/material';
const appointmentLabels=['','Foglalt','Megerősítve','Teljesítve','Lemondva','Nem jelent meg'];
export function AppointmentStatusChip({status}:{status:number}){const colors:Record<number,'default'|'success'|'warning'|'error'|'info'>={1:'info',2:'success',3:'default',4:'error',5:'warning'};return <Chip size="small" label={appointmentLabels[status]??'Ismeretlen'} color={colors[status]??'default'} variant="outlined"/>;}
