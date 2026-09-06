export const getChartColor = (name: string): string => {
  return (
    getComputedStyle(document.documentElement)
      .getPropertyValue(`--color-chart-${name}`)
      .trim() || "#94a3b8"
  );
};
