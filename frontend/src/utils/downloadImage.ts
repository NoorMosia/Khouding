/**
 * Renders a DOM element to canvas via html2canvas and triggers a PNG download.
 * The element should be positioned off-screen but rendered (not display:none).
 */
export async function downloadElementAsImage(
  element: HTMLElement,
  filename: string,
): Promise<void> {
  const html2canvas = (await import('html2canvas')).default
  const canvas = await html2canvas(element, {
    backgroundColor: null,
    scale: 2,           // 2x for retina quality
    useCORS: true,
    logging: false,
  })
  const url = canvas.toDataURL('image/png')
  const a = document.createElement('a')
  a.href = url
  a.download = filename
  a.click()
}
