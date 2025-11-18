export function generateColor(index: number) {
  const hue = (index * 40) % 360;
  return `hsl(${hue}, 70%, 50%)`;
}
