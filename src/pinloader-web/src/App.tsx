import { useEffect, useState } from 'react';
import type { Board, Pin, Section } from './types';
import { fetchBoard, fetchPins, fetchSections, fetchSectionPins } from './api';
import BoardView from './components/BoardView';
import SectionGroup from './components/SectionGroup';

interface SectionWithPins {
  section: Section;
  pins: Pin[];
}

const containerStyle: React.CSSProperties = {
  maxWidth: '1200px',
  margin: '0 auto',
  fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif',
  padding: '16px',
};

export default function App() {
  const [board, setBoard] = useState<Board | null>(null);
  const [pins, setPins] = useState<Pin[]>([]);
  const [sectionData, setSectionData] = useState<SectionWithPins[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function loadData() {
      try {
        const [boardResult, pinsResult, sectionsResult] = await Promise.all([
          fetchBoard(),
          fetchPins(),
          fetchSections(),
        ]);

        setBoard(boardResult);
        setPins(pinsResult);

        const sectionPairs = await Promise.all(
          sectionsResult.map(async (section) => ({
            section,
            pins: await fetchSectionPins(section.slug),
          }))
        );
        setSectionData(sectionPairs);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load data');
      } finally {
        setLoading(false);
      }
    }

    loadData();
  }, []);

  if (loading) return <div style={containerStyle}>Loading...</div>;
  if (error) return <div style={containerStyle}>Error: {error}</div>;

  return (
    <div style={containerStyle}>
      <h1>{board?.name}</h1>

      <h2>Pins</h2>
      <BoardView pins={pins} />

      {sectionData.map(({ section, pins: sectionPins }) => (
        <SectionGroup key={section.id} section={section} pins={sectionPins} />
      ))}
    </div>
  );
}
