/**
 * The other side of IBrowser. A game in the browser cannot write to the disk, so it hands the file to the web page,
 * and the page offers it as a download.
 *
 * @param {string} fileName
 * @param {string} mediaType for example "image/png"
 * @param {string} base64 the content of the file as text
 */
export function download(fileName, mediaType, base64) {
  const bytes = Uint8Array.from(atob(base64), (character) => character.charCodeAt(0));
  const address = URL.createObjectURL(new Blob([bytes], { type: mediaType }));

  // The link never becomes part of the page. Its property "download" turns the click into a saved file.
  Object.assign(document.createElement('a'), { href: address, download: fileName }).click();

  // The address keeps the whole picture in memory until it is released.
  setTimeout(() => URL.revokeObjectURL(address), 1000);
}
