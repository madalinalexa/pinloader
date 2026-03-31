import type { Board, Pin, Section } from './types';

const BASE = '';

export async function fetchBoard(): Promise<Board> {
  const res = await fetch(`${BASE}/api/board`);
  return res.json();
}

export async function fetchPins(): Promise<Pin[]> {
  const res = await fetch(`${BASE}/api/pins`);
  return res.json();
}

export async function fetchSections(): Promise<Section[]> {
  const res = await fetch(`${BASE}/api/sections`);
  return res.json();
}

export async function fetchSectionPins(slug: string): Promise<Pin[]> {
  const res = await fetch(`${BASE}/api/sections/${slug}/pins`);
  return res.json();
}
