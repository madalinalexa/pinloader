import type { CSSProperties } from 'react';
import type { Pin } from '../types';
import PinCard from './PinCard';

interface BoardViewProps {
  pins: Pin[];
}

const gridStyle: CSSProperties = {
  display: 'grid',
  gridTemplateColumns: 'repeat(auto-fill, minmax(280px, 1fr))',
  gap: '16px',
  padding: '16px',
};

export default function BoardView({ pins }: BoardViewProps) {
  return (
    <div style={gridStyle}>
      {pins.map((pin) => (
        <PinCard key={pin.id} pin={pin} />
      ))}
    </div>
  );
}
