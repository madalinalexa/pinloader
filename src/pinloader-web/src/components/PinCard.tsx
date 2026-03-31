import type { CSSProperties } from 'react';
import type { Pin } from '../types';

interface PinCardProps {
  pin: Pin;
}

const cardStyle: CSSProperties = {
  borderRadius: '12px',
  boxShadow: '0 2px 8px rgba(0, 0, 0, 0.1)',
  maxWidth: '300px',
  overflow: 'hidden',
  background: '#fff',
};

const imgStyle: CSSProperties = {
  width: '100%',
  display: 'block',
};

const bodyStyle: CSSProperties = {
  padding: '12px',
};

function getImageSrc(pin: Pin): string {
  const local = `/images/pins/${pin.id}/image.jpg`;
  if (pin.media?.images) {
    const keys = Object.keys(pin.media.images);
    if (keys.length > 0) {
      // Prefer the largest available image as fallback
      const best = keys.reduce((a, b) =>
        (pin.media!.images![a].width ?? 0) >= (pin.media!.images![b].width ?? 0) ? a : b
      );
      return pin.media.images[best]?.url ?? local;
    }
  }
  return local;
}

export default function PinCard({ pin }: PinCardProps) {
  const src = getImageSrc(pin);

  return (
    <div style={cardStyle}>
      <img src={src} alt={pin.title ?? ''} style={imgStyle} />
      <div style={bodyStyle}>
        {pin.title && <h3 style={{ margin: '0 0 8px' }}>{pin.title}</h3>}
        {pin.description && <p style={{ margin: 0 }}>{pin.description}</p>}
      </div>
    </div>
  );
}
