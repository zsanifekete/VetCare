import { Avatar, Button, Card, CardContent } from '@mui/material';
import ArrowBackRoundedIcon from '@mui/icons-material/ArrowBackRounded';
import { Link, useParams } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { useAuth } from '../auth';
import { apiService } from '../api';
import { EmptyState, ErrorState, Loading } from '../components/Feedback';
import { PageHeading } from '../components/PageHeading';
import type { TimelineItem } from '../types';

const dateLong = new Intl.DateTimeFormat('hu-HU', {
  year: 'numeric',
  month: 'long',
  day: 'numeric',
});

export function PetDetailsPage() {
  const { id = '' } = useParams();
  const { user } = useAuth();
  const isAdmin = user?.roles.includes('Admin') ?? false;
  const pet = useQuery({
    queryKey: ['pet', id],
    queryFn: () => apiService.pet(id),
    enabled: Boolean(id),
  });
  const timeline = useQuery({
    queryKey: ['timeline', id],
    queryFn: () => apiService.timeline(id),
    enabled: Boolean(id) && !isAdmin,
  });
  const vaccinations = useQuery({
    queryKey: ['vaccinations', id],
    queryFn: () => apiService.vaccinations(id),
    enabled: Boolean(id) && !isAdmin,
  });

  if (pet.isPending) return <Loading />;
  if (pet.isError) return <ErrorState error={pet.error} onRetry={() => pet.refetch()} />;

  const item = pet.data;
  return <>
    <Button component={Link} to="/kisallatok" startIcon={<ArrowBackRoundedIcon />} className="back-link">
      Vissza a kisállatokhoz
    </Button>
    <PageHeading
      eyebrow="KISÁLLAT ADATLAP"
      title={item.name}
      description={`${item.breedName || item.speciesName}${item.color ? ` · ${item.color}` : ''}`}
    />
    <div
      className="pet-detail-grid"
      style={isAdmin ? { gridTemplateColumns: 'minmax(0, 1fr)' } : undefined}
    >
      <Card className="profile-card">
        <CardContent>
          <div className="pet-profile-hero">
            <Avatar className="pet-avatar pet-0 pet-profile-avatar">🐾</Avatar>
            <div><h2>{item.name}</h2><span>{item.breedName || item.speciesName}</span></div>
            <span className={`active-pill ${item.isActive ? '' : 'inactive'}`}>
              <i />{item.isActive ? 'Aktív' : 'Inaktív'}
            </span>
          </div>
          <div className="profile-divider" />
          <div className="detail-facts">
            <span>Faj</span><strong>{item.speciesName}</strong>
            <span>Fajta</span><strong>{item.breedName || 'Nincs megadva'}</strong>
            <span>Neme</span><strong>{['Hím', 'Nőstény', 'Ismeretlen'][item.gender] ?? 'Ismeretlen'}</strong>
            <span>Született</span><strong>{item.dateOfBirth ? dateLong.format(new Date(item.dateOfBirth)) : 'Nincs megadva'}</strong>
            <span>Testsúly</span><strong>{item.weight ? `${item.weight} kg` : 'Nincs megadva'}</strong>
            <span>Mikrochip</span><strong>{item.microchipNumber || 'Nincs megadva'}</strong>
          </div>
        </CardContent>
      </Card>
      {!isAdmin && <div className="pet-health-column">
        <Card className="panel">
          <CardContent>
            <div className="panel-heading">
              <div><span className="eyebrow">ELŐZMÉNYEK</span><h2>Egészségügyi idővonal</h2></div>
            </div>
            {timeline.isPending ? <Loading /> : timeline.isError ? <ErrorState error={timeline.error} onRetry={() => timeline.refetch()} /> : timeline.data?.length
              ? <div className="timeline">
                {[...timeline.data].sort((a: TimelineItem, b: TimelineItem) => new Date(b.date).getTime() - new Date(a.date).getTime()).map(entry =>
                  <div className="timeline-item" key={`${entry.entryType}-${entry.id}`}>
                    <div className="timeline-marker" />
                    <div>
                      <time>{dateLong.format(new Date(entry.date))}</time>
                      <strong>{entry.title}</strong>
                      <p>{entry.description}</p>
                      <span className="timeline-type">{entry.entryType}</span>
                    </div>
                  </div>,
                )}
              </div>
              : <EmptyState title="Még nincs egészségügyi előzmény" description="A rögzített vizsgálatok és megjegyzések itt jelennek meg." />}
          </CardContent>
        </Card>
        <Card className="panel">
          <CardContent>
            <div className="panel-heading">
              <div><span className="eyebrow">VÉDETTSÉG</span><h2>Oltási előzmények</h2></div>
            </div>
            {vaccinations.data?.length
              ? <div className="vaccine-list">{vaccinations.data.map(vaccination =>
                <div className="vaccine-row" key={vaccination.id}>
                  <div className="vaccine-icon">✚</div>
                  <div>
                    <strong>{vaccination.vaccineName}</strong>
                    <span>Beadva: {dateLong.format(new Date(vaccination.administeredAt))}</span>
                  </div>
                  <span className="vaccine-due">
                    {vaccination.nextDueDate ? `Következő: ${dateLong.format(new Date(vaccination.nextDueDate))}` : 'Nincs esedékesség'}
                  </span>
                </div>,
              )}</div>
              : vaccinations.isPending
                ? <Loading />
                : <EmptyState title="Még nincs oltás rögzítve" description="Az oltások később itt lesznek láthatók." />}
          </CardContent>
        </Card>
      </div>}
    </div>
  </>;
}
