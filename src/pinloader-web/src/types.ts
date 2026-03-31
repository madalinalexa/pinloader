export interface PinImage {
  url: string;
  width: number;
  height: number;
}

export interface Pin {
  id: string;
  title: string | null;
  description: string | null;
  link: string | null;
  dominant_color: string | null;
  created_at: string | null;
  media: {
    media_type: string | null;
    images: Record<string, PinImage> | null;
  } | null;
}

export interface Board {
  id: string;
  name: string;
  description: string | null;
  pin_count: number;
}

export interface Section {
  id: string;
  title: string;
  slug: string;
  pin_count: number;
  pins?: Pin[];
}
