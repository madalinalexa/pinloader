import type { CSSProperties } from 'react';
import type { Section, Pin } from '../types';
import BoardView from './BoardView';

interface SectionGroupProps {
  section: Section;
  pins: Pin[];
}

const sectionStyle: CSSProperties = {
  marginBottom: '24px',
  paddingBottom: '16px',
  borderBottom: '1px solid #e0e0e0',
};

const headerStyle: CSSProperties = {
  margin: '0 0 8px',
  padding: '0 16px',
};

export default function SectionGroup({ section, pins }: SectionGroupProps) {
  return (
    <div style={sectionStyle}>
      <h2 style={headerStyle}>{section.title}</h2>
      <BoardView pins={pins} />
    </div>
  );
}
